using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Models;
using Spa.ViewModels;
using System.Text.RegularExpressions;

namespace Spa.Controllers
{
    /// <summary>
    /// Libro de Reclamaciones virtual. Es público (no exige cuenta): cualquier consumidor
    /// puede registrar un reclamo o una queja, como exige el Código de Protección al Consumidor.
    /// Rutas propias para que funcione tanto /LibroReclamaciones como /LibroReclamaciones/Index.
    /// </summary>
    [Route("LibroReclamaciones")]
    public class LibroReclamacionesController : Controller
    {
        private readonly SpaDbContext _context;
        private readonly IConfiguration _config;

        public LibroReclamacionesController(SpaDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            ViewBag.Empresa = EmpresaInfo.Desde(_config);
            return View(new ReclamoViewModel());
        }

        [HttpPost("")]
        [HttpPost("Index")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ReclamoViewModel model)
        {
            ViewBag.Empresa = EmpresaInfo.Desde(_config);

            // Campo trampa: los bots lo llenan, las personas no lo ven
            if (!string.IsNullOrEmpty(model.SitioWeb))
                return RedirectToAction(nameof(Index));

            model.Nombres = Limpiar(model.Nombres);
            model.Apellidos = Limpiar(model.Apellidos);
            model.NumeroDocumento = (model.NumeroDocumento ?? string.Empty).Trim().ToUpperInvariant();
            model.Domicilio = Limpiar(model.Domicilio);
            model.Telefono = (model.Telefono ?? string.Empty).Replace(" ", "").Trim();
            model.Correo = (model.Correo ?? string.Empty).Trim().ToLowerInvariant();
            model.Apoderado = string.IsNullOrWhiteSpace(model.Apoderado) ? null : Limpiar(model.Apoderado);
            model.DescripcionBien = (model.DescripcionBien ?? string.Empty).Trim();
            model.Detalle = (model.Detalle ?? string.Empty).Trim();
            model.Pedido = (model.Pedido ?? string.Empty).Trim();

            ModelState.Clear();
            if (!TryValidateModel(model))
                return View(model);

            var reclamo = new Reclamo
            {
                Token = Guid.NewGuid().ToString("N"),
                Fecha = HoraPeru.Ahora,
                Nombres = model.Nombres,
                Apellidos = model.Apellidos,
                TipoDocumento = model.TipoDocumento,
                NumeroDocumento = model.NumeroDocumento,
                Domicilio = model.Domicilio,
                Telefono = model.Telefono,
                Correo = model.Correo,
                EsMenorDeEdad = model.EsMenorDeEdad,
                Apoderado = model.EsMenorDeEdad ? model.Apoderado : null,
                TipoBien = model.TipoBien,
                MontoReclamado = model.MontoReclamado,
                DescripcionBien = model.DescripcionBien,
                Tipo = model.Tipo,
                Detalle = model.Detalle,
                Pedido = model.Pedido,
                Estado = Reclamo.EstadoPendiente
            };

            _context.Reclamos.Add(reclamo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Constancia), new { id = reclamo.Token });
        }

        // La constancia solo se abre con el código secreto (no con el número correlativo)
        [HttpGet("Constancia/{id}")]
        public async Task<IActionResult> Constancia(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length != 32)
                return NotFound();

            var reclamo = await _context.Reclamos.AsNoTracking().FirstOrDefaultAsync(r => r.Token == id);
            if (reclamo == null)
                return NotFound();

            ViewBag.Empresa = EmpresaInfo.Desde(_config);
            return View(reclamo);
        }

        private static string Limpiar(string? texto) =>
            Regex.Replace((texto ?? string.Empty).Trim(), @"\s+", " ");
    }
}