using Microsoft.AspNetCore.Mvc;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Models;
using System.Text.RegularExpressions;

namespace Spa.Controllers
{
    /// <summary>Procesa el formulario "¿Tienes una consulta? Escríbenos" del footer.</summary>
    public class ContactoController : Controller
    {
        private readonly SpaDbContext _context;

        public ContactoController(SpaDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enviar(string? nombre, string? correo, string? mensaje, string? volverA)
        {
            nombre = Regex.Replace((nombre ?? string.Empty).Trim(), @"\s+", " ");
            correo = (correo ?? string.Empty).Trim().ToLowerInvariant();
            mensaje = (mensaje ?? string.Empty).Trim();

            string? error = null;
            if (nombre.Length < 2 || nombre.Length > 60)
                error = "Escribe tu nombre (entre 2 y 60 caracteres).";
            else if (correo.Length > 100 || !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$"))
                error = "Escribe un correo válido.";
            else if (mensaje.Length < 10 || mensaje.Length > 1000)
                error = "El mensaje debe tener entre 10 y 1000 caracteres.";

            if (error != null)
            {
                TempData["ContactoError"] = error;
            }
            else
            {
                _context.MensajesContacto.Add(new MensajeContacto
                {
                    Nombre = nombre,
                    Correo = correo,
                    Mensaje = mensaje,
                    Fecha = HoraPeru.Ahora
                });
                await _context.SaveChangesAsync();
                TempData["ContactoOk"] = "¡Gracias! Recibimos tu mensaje y te responderemos pronto.";
            }

            var destino = !string.IsNullOrEmpty(volverA) && Url.IsLocalUrl(volverA) ? volverA : "/Home/Index";
            return LocalRedirect(destino + "#contacto");
        }
    }
}
