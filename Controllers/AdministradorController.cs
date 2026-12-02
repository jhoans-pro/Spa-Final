using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Interfaces;
using Spa.Models;
using Spa.Services;

namespace Spa.Controllers
{
    /// <summary>
    /// Todo el controlador exige sesión de administrador ([SoloAdmin]),
    /// excepto las acciones marcadas con [PermitirAnonimo] (el login).
    /// </summary>
    [SoloAdmin]
    public class AdministradorController : Controller
    {
        private const string TipoLogin = "admin";
        private const int TamanioPagina = 20;
        private const long MaxBytesImagen = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] ExtensionesImagen = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly SpaDbContext _context;
        private readonly IPromocionService _promocionService;
        private readonly PasswordService _passwords;
        private readonly LimitadorIntentos _limitador;
        private readonly IWebHostEnvironment _env;

        public AdministradorController(
            SpaDbContext context,
            IPromocionService promocionService,
            PasswordService passwords,
            LimitadorIntentos limitador,
            IWebHostEnvironment env)
        {
            _context = context;
            _promocionService = promocionService;
            _passwords = passwords;
            _limitador = limitador;
            _env = env;
        }

        // ═══════════════════════════ LOGIN / LOGOUT ═══════════════════════════

        [HttpGet]
        [PermitirAnonimo]
        public IActionResult Login(string? returnUrl)
        {
            if (HttpContext.Session.GetInt32(SoloAdminAttribute.ClaveSesionId).HasValue)
                return RedirigirLocal(returnUrl);

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [PermitirAnonimo]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string usuario, string password, string? returnUrl)
        {
            usuario = (usuario ?? string.Empty).Trim();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Usuario = usuario;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Ingresa usuario y contraseña.";
                return View();
            }

            if (_limitador.EstaBloqueado(TipoLogin, usuario, ip))
            {
                ViewBag.Error = $"Demasiados intentos fallidos. Espera {LimitadorIntentos.Bloqueo.TotalMinutes:0} minutos.";
                return View();
            }

            var admin = await _context.Administradores.FirstOrDefaultAsync(a => a.Usuario == usuario);
            var resultado = _passwords.Verificar(admin?.Password, password);

            if (admin == null || resultado == ResultadoPassword.Incorrecta)
            {
                _limitador.RegistrarFallo(TipoLogin, usuario, ip);
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }

            if (resultado == ResultadoPassword.CorrectaRequiereRehash)
            {
                admin.Password = _passwords.Hashear(password);
                await _context.SaveChangesAsync();
            }

            _limitador.Limpiar(TipoLogin, usuario, ip);

            HttpContext.Session.SetInt32(SoloAdminAttribute.ClaveSesionId, admin.Id);
            HttpContext.Session.SetString(SoloAdminAttribute.ClaveSesionUsuario, admin.Usuario);

            return RedirigirLocal(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SoloAdminAttribute.ClaveSesionId);
            HttpContext.Session.Remove(SoloAdminAttribute.ClaveSesionUsuario);
            return RedirectToAction(nameof(Login));
        }

        // ═══════════════════════════ PANEL ═══════════════════════════

        public async Task<IActionResult> Panel(int pagina = 1, int paginaClientes = 1, string? buscar = null)
        {
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalCitas = await _context.Citas.CountAsync();
            ViewBag.TotalPromociones = await _context.Promociones.CountAsync();
            ViewBag.TotalServicios = await _context.Servicios.CountAsync();

            var pendientes = await _context.Reclamos.AsNoTracking()
                .Where(r => r.Estado == Spa.Models.Reclamo.EstadoPendiente)
                .Select(r => r.Fecha)
                .ToListAsync();
            ViewBag.ReclamosPendientes = pendientes.Count;
            ViewBag.ReclamosVencidos = pendientes.Count(f => HoraPeru.Hoy > DiasHabiles.Sumar(f, DiasHabiles.PlazoReclamo));

            // Citas paginadas (antes se cargaban TODAS)
            int totalCitas = ViewBag.TotalCitas;
            int paginasCitas = Math.Max(1, (int)Math.Ceiling(totalCitas / (double)TamanioPagina));
            pagina = Math.Clamp(pagina, 1, paginasCitas);

            var citas = await _context.Citas
                .AsNoTracking()
                .Include(c => c.Cliente)
                .Include(c => c.Servicio)
                .OrderByDescending(c => c.FechaHora)
                .Skip((pagina - 1) * TamanioPagina)
                .Take(TamanioPagina)
                .ToListAsync();

            // Clientes con búsqueda y paginación
            var consultaClientes = _context.Clientes.AsNoTracking();
            buscar = buscar?.Trim();
            if (!string.IsNullOrEmpty(buscar))
            {
                consultaClientes = consultaClientes.Where(c =>
                    c.Dni.Contains(buscar) ||
                    c.Nombre.Contains(buscar) ||
                    c.Apellido.Contains(buscar) ||
                    (c.Correo != null && c.Correo.Contains(buscar)));
            }

            int totalClientesFiltro = await consultaClientes.CountAsync();
            int paginasClientes = Math.Max(1, (int)Math.Ceiling(totalClientesFiltro / (double)TamanioPagina));
            paginaClientes = Math.Clamp(paginaClientes, 1, paginasClientes);

            ViewBag.Clientes = await consultaClientes
                .OrderByDescending(c => c.Id)
                .Skip((paginaClientes - 1) * TamanioPagina)
                .Take(TamanioPagina)
                .ToListAsync();

            ViewBag.Mensajes = await _context.MensajesContacto
                .AsNoTracking()
                .OrderByDescending(m => m.Fecha)
                .Take(20)
                .ToListAsync();

            ViewBag.Pagina = pagina;
            ViewBag.PaginasCitas = paginasCitas;
            ViewBag.PaginaClientes = paginaClientes;
            ViewBag.PaginasClientes = paginasClientes;
            ViewBag.Buscar = buscar;

            return View(citas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarCita(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita != null)
            {
                _context.Citas.Remove(cita);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Cita eliminada correctamente.";
            }
            return RedirectToAction(nameof(Panel));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return RedirectToAction(nameof(Panel));

            // Integridad: no se borra el historial de ingresos sin que el administrador lo decida cita por cita
            int citas = await _context.Citas.CountAsync(c => c.ClienteId == id);
            if (citas > 0)
            {
                TempData["Error"] = $"No se puede eliminar a {cliente.Nombre} {cliente.Apellido}: tiene {citas} cita(s) registrada(s). " +
                                    "Elimine primero sus citas si realmente desea borrarlo.";
                return RedirectToAction(nameof(Panel));
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Cliente eliminado correctamente.";
            return RedirectToAction(nameof(Panel));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarMensaje(int id)
        {
            var mensaje = await _context.MensajesContacto.FindAsync(id);
            if (mensaje != null)
            {
                _context.MensajesContacto.Remove(mensaje);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Mensaje eliminado.";
            }
            return RedirectToAction(nameof(Panel));
        }

        // ═══════════════════════════ LIBRO DE RECLAMACIONES ═══════════════════════════

        [HttpGet]
        public async Task<IActionResult> Reclamos(string? estado = null, int pagina = 1)
        {
            var consulta = _context.Reclamos.AsNoTracking();
            if (estado == Spa.Models.Reclamo.EstadoPendiente || estado == Spa.Models.Reclamo.EstadoAtendido)
                consulta = consulta.Where(r => r.Estado == estado);
            else
                estado = null;

            int total = await consulta.CountAsync();
            int paginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanioPagina));
            pagina = Math.Clamp(pagina, 1, paginas);

            var reclamos = await consulta
                .OrderBy(r => r.Estado == Spa.Models.Reclamo.EstadoPendiente ? 0 : 1)   // pendientes primero
                .ThenBy(r => r.Fecha)                                         // los más antiguos (más urgentes) arriba
                .Skip((pagina - 1) * TamanioPagina)
                .Take(TamanioPagina)
                .ToListAsync();

            ViewBag.Estado = estado;
            ViewBag.Pagina = pagina;
            ViewBag.Paginas = paginas;
            ViewBag.Pendientes = await _context.Reclamos.CountAsync(r => r.Estado == Spa.Models.Reclamo.EstadoPendiente);

            return View(reclamos);
        }

        [HttpGet]
        public async Task<IActionResult> Reclamo(int id)
        {
            var reclamo = await _context.Reclamos.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (reclamo == null) return NotFound();
            return View(reclamo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResponderReclamo(int id, string? respuesta)
        {
            var reclamo = await _context.Reclamos.FirstOrDefaultAsync(r => r.Id == id);
            if (reclamo == null) return NotFound();

            respuesta = (respuesta ?? string.Empty).Trim();
            if (respuesta.Length < 20 || respuesta.Length > 2000)
            {
                TempData["Error"] = "La respuesta debe tener entre 20 y 2000 caracteres.";
                return RedirectToAction(nameof(Reclamo), new { id });
            }

            reclamo.Respuesta = respuesta;
            reclamo.FechaRespuesta = HoraPeru.Ahora;
            reclamo.Estado = Spa.Models.Reclamo.EstadoAtendido;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Reclamo N.º {reclamo.Codigo} marcado como atendido. Recuerda enviar la respuesta a {reclamo.Correo}.";
            return RedirectToAction(nameof(Reclamos));
        }

        // ═══════════════════════════ PROMOCIONES ═══════════════════════════

        [HttpGet]
        public async Task<IActionResult> Promociones()
        {
            var promociones = await _promocionService.ObtenerTodasAsync();
            return View(promociones);
        }

        [HttpGet]
        public IActionResult CrearPromocion() => View(new Promocion
        {
            Precio = 100,
            FechaInicio = HoraPeru.Hoy,
            FechaFin = HoraPeru.Hoy.AddDays(30)
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearPromocion(Promocion promocion, IFormFile? archivoImagen)
        {
            ModelState.Remove(nameof(Promocion.Imagen));
            ValidarPeriodo(promocion);

            // Al crear no tiene sentido registrar una campaña que ya terminó
            if (promocion.EstaVencida(HoraPeru.Hoy))
            {
                ModelState.AddModelError(nameof(Promocion.FechaFin), "La fecha de fin no puede ser anterior a hoy.");
            }

            if (archivoImagen == null || archivoImagen.Length == 0)
            {
                ModelState.AddModelError(nameof(Promocion.Imagen), "Sube una imagen para la promoción.");
            }
            else
            {
                ValidarImagen(archivoImagen);
            }

            if (!ModelState.IsValid)
            {
                return View(promocion);
            }

            promocion.Imagen = await GuardarImagenAsync(archivoImagen!);
            await _promocionService.CrearAsync(promocion);
            TempData["Mensaje"] = "Promoción creada correctamente.";

            return RedirectToAction(nameof(Promociones));
        }

        [HttpGet]
        public async Task<IActionResult> EditarPromocion(int id)
        {
            var promo = await _promocionService.ObtenerPorIdAsync(id);
            if (promo == null) return NotFound();
            return View(promo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPromocion(Promocion promocion, IFormFile? archivoImagen)
        {
            ModelState.Remove(nameof(Promocion.Imagen));
            ValidarPeriodo(promocion);

            var actual = await _context.Promociones.AsNoTracking().FirstOrDefaultAsync(p => p.Id == promocion.Id);
            if (actual == null) return NotFound();

            // La imagen no se toma del formulario: se conserva la actual salvo que se suba otra
            promocion.Imagen = actual.Imagen;

            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                ValidarImagen(archivoImagen);
            }

            if (!ModelState.IsValid)
            {
                return View(promocion);
            }

            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                promocion.Imagen = await GuardarImagenAsync(archivoImagen);
            }

            bool marcadaActiva = promocion.Activa;
            await _promocionService.ActualizarAsync(promocion);

            TempData["Mensaje"] = marcadaActiva && !promocion.Activa
                ? "Cambios guardados. La promoción quedó INACTIVA porque su fecha de fin ya pasó."
                : "Promoción actualizada correctamente.";

            return RedirectToAction(nameof(Promociones));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarPromocion(int id)
        {
            await _promocionService.EliminarAsync(id);
            TempData["Mensaje"] = "Promoción eliminada.";
            return RedirectToAction(nameof(Promociones));
        }

        // ═══════════════════════════ AUXILIARES ═══════════════════════════

        // Regla común: el período debe ser coherente (inicio <= fin)
        private void ValidarPeriodo(Promocion promocion)
        {
            if (promocion.FechaInicio.HasValue &&
                promocion.FechaFin.HasValue &&
                promocion.FechaFin.Value.Date < promocion.FechaInicio.Value.Date)
            {
                ModelState.AddModelError(nameof(Promocion.FechaFin),
                    "La fecha de fin no puede ser anterior a la fecha de inicio.");
            }
        }

        private void ValidarImagen(IFormFile archivo)
        {
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!ExtensionesImagen.Contains(extension))
            {
                ModelState.AddModelError(nameof(Promocion.Imagen), "Formato no permitido. Usa JPG, PNG o WEBP.");
                return;
            }

            if (archivo.Length > MaxBytesImagen)
            {
                ModelState.AddModelError(nameof(Promocion.Imagen), "La imagen no puede pesar más de 2 MB.");
                return;
            }

            if (!EsImagenReal(archivo))
            {
                ModelState.AddModelError(nameof(Promocion.Imagen), "El archivo no es una imagen válida.");
            }
        }

        // Revisa la "firma" de los primeros bytes: un .exe renombrado a .jpg no pasa
        private static bool EsImagenReal(IFormFile archivo)
        {
            Span<byte> cabecera = stackalloc byte[12];
            using var stream = archivo.OpenReadStream();
            int leidos = stream.Read(cabecera);
            if (leidos < 12) return false;

            bool jpg = cabecera[0] == 0xFF && cabecera[1] == 0xD8 && cabecera[2] == 0xFF;
            bool png = cabecera[0] == 0x89 && cabecera[1] == 0x50 && cabecera[2] == 0x4E && cabecera[3] == 0x47;
            bool webp = cabecera[0] == 0x52 && cabecera[1] == 0x49 && cabecera[2] == 0x46 && cabecera[3] == 0x46 &&
                        cabecera[8] == 0x57 && cabecera[9] == 0x45 && cabecera[10] == 0x42 && cabecera[11] == 0x50;
            return jpg || png || webp;
        }

        /// <summary>Guarda en wwwroot/images/promociones con un nombre único y devuelve la ruta relativa.</summary>
        private async Task<string> GuardarImagenAsync(IFormFile archivo)
        {
            var carpeta = Path.Combine(_env.WebRootPath, "images", "promociones");
            Directory.CreateDirectory(carpeta);

            var nombre = $"{Guid.NewGuid():N}{Path.GetExtension(archivo.FileName).ToLowerInvariant()}";
            await using var destino = System.IO.File.Create(Path.Combine(carpeta, nombre));
            await archivo.CopyToAsync(destino);

            return $"promociones/{nombre}";
        }

        private IActionResult RedirigirLocal(string? returnUrl) =>
            !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Panel));
    }
}
