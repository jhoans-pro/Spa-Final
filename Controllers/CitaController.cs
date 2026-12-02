using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Interfaces;
using Spa.Models;
using Spa.Services;
using Spa.ViewModels;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Spa.Controllers
{
    public class CitaController : Controller
    {
        private readonly ICitaService _citaService;
        private readonly CatalogoService _catalogo;
        private readonly DisponibilidadService _disponibilidad;
        private readonly SpaDbContext _context;

        private const string VistaCita = "~/Views/Home/cita.cshtml";

        public CitaController(
            ICitaService citaService,
            CatalogoService catalogo,
            DisponibilidadService disponibilidad,
            SpaDbContext context)
        {
            _citaService = citaService;
            _catalogo = catalogo;
            _disponibilidad = disponibilidad;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(Crear));

        // GET: /Cita/Crear?servicio=masaje-relajante&duracion=60 min&fecha=2026-11-25&hora=11:00&personas=1
        // Solo clientes con cuenta: un invitado es enviado al login y vuelve aquí al entrar.
        [HttpGet]
        [SoloCliente]
        public async Task<IActionResult> Crear(
            string? servicio, string? duracion, string? fecha, string? hora, int? personas, bool asistente = false)
        {
            var cliente = await ObtenerClienteSesionAsync();
            if (cliente == null)
                return RedirectToAction("Login", "Cliente", new { returnUrl = "/Cita/Crear" });

            var modelo = new CitaFormViewModel
            {
                Servicio = servicio,
                Duracion = duracion,
                Fecha = fecha,
                Hora = hora,
                CantidadPersonas = personas is >= 1 and <= CatalogoServicios.MaxPersonas ? personas.Value : 1,
                Telefono = cliente.Telefono
            };

            ViewBag.DesdeAsistente = asistente;
            return await MostrarFormularioAsync(modelo, cliente);
        }

        [HttpPost]
        [SoloCliente]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CitaFormViewModel form)
        {
            // ── 1. Cliente: SIEMPRE el de la sesión (los datos personales salen de la BD) ──
            var cliente = await ObtenerClienteSesionAsync(tracking: true);
            if (cliente == null)
                return RedirectToAction("Login", "Cliente", new { returnUrl = "/Cita/Crear" });

            form.Telefono = (form.Telefono ?? string.Empty).Replace(" ", "").Trim();
            if (!Regex.IsMatch(form.Telefono, @"^9\d{8}$"))
                ModelState.AddModelError(nameof(form.Telefono), "Ingresa un celular válido de 9 dígitos que empiece con 9.");

            // ── 2. Servicio, precio y duración (siempre desde la BD) ──
            var opcion = await _catalogo.ResolverAsync(form.Servicio, form.Duracion);
            if (string.IsNullOrWhiteSpace(form.Servicio))
                ModelState.AddModelError(nameof(form.Servicio), "Selecciona un servicio.");
            else if (opcion == null && form.Servicio.StartsWith(CatalogoServicios.PrefijoPromocion))
                ModelState.AddModelError(nameof(form.Servicio), "La promoción seleccionada ya no está disponible.");
            else if (opcion == null && CatalogoServicios.NombrePorSlug(form.Servicio) == null)
                ModelState.AddModelError(nameof(form.Servicio), "Selecciona un servicio válido.");
            else if (opcion == null)
                ModelState.AddModelError(nameof(form.Duracion), "Selecciona una duración válida para este servicio.");

            // ── 3. Personas ("Para dos": el precio ya es por pareja) ──
            int unidadesCobro = 1;
            if (opcion?.ParaDos == true)
            {
                form.CantidadPersonas = 2;
            }
            else
            {
                if (form.CantidadPersonas < 1 || form.CantidadPersonas > CatalogoServicios.MaxPersonas)
                    ModelState.AddModelError(nameof(form.CantidadPersonas),
                        $"La cantidad de personas debe estar entre 1 y {CatalogoServicios.MaxPersonas}.");
                else
                    unidadesCobro = form.CantidadPersonas;
            }

            // ── 4. Fecha y hora ──
            var okFecha = DateTime.TryParseExact(
                $"{form.Fecha} {form.Hora}", "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaHora);

            if (!okFecha)
                ModelState.AddModelError(nameof(form.Fecha), "Selecciona una fecha y una hora válidas.");
            else if (opcion != null)
            {
                var errorHorario = HorarioAtencion.Validar(fechaHora, opcion.Minutos, HoraPeru.Ahora);
                if (errorHorario != null)
                    ModelState.AddModelError(nameof(form.Hora), errorHorario);
            }

            if (!ModelState.IsValid || opcion == null)
                return await MostrarFormularioAsync(form, cliente);

            // ── 5. Cruces de horario (mismo servicio o mismo cliente) ──
            var cruce = await _disponibilidad.BuscarCruceAsync(opcion.Nombre, fechaHora, opcion.Minutos, cliente.Id);
            if (cruce != null)
            {
                ModelState.AddModelError(nameof(form.Hora), cruce);
                return await MostrarFormularioAsync(form, cliente);
            }

            // ── 6. Servicio en BD (las promociones se registran como servicio de 90 min) ──
            var servicioBd = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Nombre == opcion.Nombre && s.Duracion == opcion.Duracion);

            if (servicioBd == null)
            {
                servicioBd = new Servicio { Nombre = opcion.Nombre, Duracion = opcion.Duracion, PrecioBase = opcion.Precio };
                _context.Servicios.Add(servicioBd);
                await _context.SaveChangesAsync();
            }

            // ── 7. Registrar ──
            cliente.Telefono = form.Telefono;

            ICalculadorDescuento estrategia = cliente.TipoCliente == "VIP"
                ? new DescuentoVIP()
                : new SinDescuento();

            // Copia con el precio que corresponde (en promociones, el precio de la promoción)
            var servicioCobro = new Servicio
            {
                Id = servicioBd.Id,
                Nombre = servicioBd.Nombre,
                Duracion = servicioBd.Duracion,
                PrecioBase = opcion.Precio
            };

            Cita cita;
            try
            {
                cita = await _citaService.AgendarCitaAsync(
                    cliente, servicioCobro, fechaHora, form.CantidadPersonas, unidadesCobro, estrategia);
            }
            catch (CitaDuplicadaException ex)
            {
                ModelState.AddModelError(nameof(form.Hora), ex.Message);
                return await MostrarFormularioAsync(form, cliente);
            }

            TempData["MensajeExito"] =
                $"¡Cita registrada! {cita.Servicio.Nombre} el {cita.FechaHora:dd/MM/yyyy} a las {cita.FechaHora:HH:mm} " +
                $"para {cita.CantidadPersonas} persona(s). Total a pagar: S/ {cita.TotalFinal:0.00}.";

            return RedirectToAction(nameof(Crear));
        }

        // GET: /Cita/Disponibilidad?servicio=masaje-relajante&duracion=60 min&fecha=2026-11-25
        // Devuelve los turnos libres. No expone datos de otros clientes.
        [HttpGet]
        public async Task<IActionResult> Disponibilidad(string? servicio, string? duracion, string? fecha)
        {
            if (!DateTime.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
                return Json(new { horas = Array.Empty<string>(), mensaje = "Fecha inválida." });

            var opcion = await _catalogo.ResolverAsync(servicio, duracion);
            if (opcion == null)
                return Json(new { horas = Array.Empty<string>(), mensaje = "Servicio o duración no válidos." });

            var clienteId = HttpContext.Session.GetInt32("ClienteId") ?? 0;
            var horas = await _disponibilidad.HorasLibresAsync(opcion.Nombre, opcion.Minutos, dia, clienteId);

            return Json(new
            {
                horas,
                mensaje = horas.Count == 0 ? "No quedan horarios libres ese día. Prueba con otra fecha." : null
            });
        }

        // ── Helpers ─────────────────────────────────────────────────────────

        private async Task<Cliente?> ObtenerClienteSesionAsync(bool tracking = false)
        {
            var id = HttpContext.Session.GetInt32("ClienteId");
            if (!id.HasValue) return null;

            var consulta = tracking ? _context.Clientes : _context.Clientes.AsNoTracking();
            var cliente = await consulta.FirstOrDefaultAsync(c => c.Id == id.Value);

            if (cliente == null)
                HttpContext.Session.Clear();   // la cuenta ya no existe

            return cliente;
        }

        /// <summary>Carga catálogo (precios desde BD), promociones vigentes y datos del cliente para la vista.</summary>
        private async Task<IActionResult> MostrarFormularioAsync(CitaFormViewModel modelo, Cliente? cliente)
        {
            var catalogo = await _catalogo.ObtenerAsync();

            ViewBag.Catalogo = catalogo;
            ViewBag.CatalogoJson = JsonSerializer.Serialize(catalogo,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            ViewBag.ClienteSesion = cliente;
            ViewBag.EsVip = cliente?.TipoCliente == "VIP";

            return View(VistaCita, modelo);
        }

        // ════════════════════════ REPORTE DE CITAS POR PERÍODO ════════════════════════

        // GET: /Cita/ReporteCitas?fechaInicio=2026-11-01&fechaFin=2026-11-30
        [HttpGet]
        [SoloAdmin]
        public async Task<IActionResult> ReporteCitas(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var (inicio, fin, error) = PeriodoReporte.Normalizar(fechaInicio, fechaFin, HoraPeru.Hoy);

            var modelo = new ReporteCitasViewModel
            {
                FechaInicio = inicio,
                FechaFin = fin,
                Error = error
            };

            if (error == null)
            {
                modelo.Citas = await ConsultarCitasAsync(inicio, fin);

                modelo.ResumenPorServicio = modelo.Citas
                    .GroupBy(c => c.Servicio)
                    .Select(g => new ReporteResumenServicio
                    {
                        Servicio = g.Key,
                        Citas = g.Count(),
                        Total = g.Sum(c => c.TotalFinal)
                    })
                    .OrderByDescending(r => r.Citas)
                    .ToList();
            }

            return View(modelo);
        }

        // GET: /Cita/DescargarReporteCsv?fechaInicio=...&fechaFin=...
        [HttpGet]
        [SoloAdmin]
        public async Task<IActionResult> DescargarReporteCsv(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var (inicio, fin, error) = PeriodoReporte.Normalizar(fechaInicio, fechaFin, HoraPeru.Hoy);
            if (error != null)
            {
                return BadRequest(error);
            }

            var citas = await ConsultarCitasAsync(inicio, fin);
            var inv = System.Globalization.CultureInfo.InvariantCulture;

            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"Reporte de citas del {inicio:dd/MM/yyyy} al {fin:dd/MM/yyyy}");
            builder.AppendLine("ID;Cliente;DNI;Servicio;Fecha y Hora;Personas;Total;Confirmada");

            foreach (var c in citas)
            {
                builder.AppendLine(string.Join(";",
                    c.Id,
                    Csv(c.Cliente),
                    Csv(c.Dni),
                    Csv(c.Servicio),
                    c.FechaHora.ToString("yyyy-MM-dd HH:mm", inv),
                    c.CantidadPersonas,
                    c.TotalFinal.ToString("0.00", inv),
                    c.Confirmada ? "Si" : "No"));
            }

            builder.AppendLine($";;;;TOTAL;{citas.Sum(c => c.CantidadPersonas)};{citas.Sum(c => c.TotalFinal).ToString("0.00", inv)};");

            var bytes = System.Text.Encoding.UTF8.GetPreamble()
                .Concat(System.Text.Encoding.UTF8.GetBytes(builder.ToString()))
                .ToArray();

            return File(bytes, "text/csv", $"Reporte_Citas_{inicio:yyyyMMdd}_{fin:yyyyMMdd}.csv");
        }

        /// <summary>
        /// Consulta optimizada: el filtro por fecha se ejecuta en MySQL (WHERE ... BETWEEN)
        /// y solo se traen las columnas necesarias (proyección), sin tracking.
        /// Usa el índice IX_Citas_FechaHora.
        /// </summary>
        private Task<List<ReporteCitaItem>> ConsultarCitasAsync(DateTime inicio, DateTime fin)
        {
            var desde = inicio.Date;            // 00:00 del día inicial (incluido)
            var hasta = fin.Date.AddDays(1);    // 00:00 del día siguiente al final (excluido)

            return _context.Citas
                .AsNoTracking()
                .Where(c => c.FechaHora >= desde && c.FechaHora < hasta)
                .OrderBy(c => c.FechaHora)
                .Select(c => new ReporteCitaItem
                {
                    Id = c.Id,
                    Cliente = c.Cliente.Nombre + " " + c.Cliente.Apellido,
                    Dni = c.Cliente.Dni,
                    Servicio = c.Servicio.Nombre,
                    FechaHora = c.FechaHora,
                    CantidadPersonas = c.CantidadPersonas,
                    TotalFinal = c.TotalFinal,
                    Confirmada = c.Confirmada
                })
                .ToListAsync();
        }

        // Evita que un ';' o comillas en un nombre rompan las columnas del CSV
        private static string Csv(string? valor)
        {
            valor ??= string.Empty;

            // Evita "inyección de fórmulas" al abrir el CSV en Excel (=, +, -, @)
            if (valor.Length > 0 && "=+-@".Contains(valor[0]))
                valor = "'" + valor;

            return valor.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
                ? "\"" + valor.Replace("\"", "\"\"") + "\""
                : valor;
        }
    }
}
