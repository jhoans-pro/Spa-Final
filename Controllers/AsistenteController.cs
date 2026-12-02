using Microsoft.AspNetCore.Mvc;
using Spa.Infrastructure;
using Spa.Services;

namespace Spa.Controllers
{
    /// <summary>
    /// Datos para el asistente virtual (chat de ayuda). Solo información pública:
    /// servicios, precios, promociones vigentes y horario. No expone datos de clientes.
    /// </summary>
    public class AsistenteController : Controller
    {
        private readonly CatalogoService _catalogo;

        public AsistenteController(CatalogoService catalogo)
        {
            _catalogo = catalogo;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Datos()
        {
            var catalogo = await _catalogo.ObtenerAsync();
            var tipo = HttpContext.Session.GetString("ClienteTipo");

            return Json(new
            {
                logueado = HttpContext.Session.GetInt32("ClienteId").HasValue,
                nombre = HttpContext.Session.GetString("ClienteNombre"),
                esVip = tipo == "VIP",
                horario = HorarioAtencion.TextoCompleto,
                maxPersonas = CatalogoServicios.MaxPersonas,
                maxDias = HorarioAtencion.MaxDiasAnticipacion,
                servicios = catalogo
                    .Where(c => c.Value.Opciones.Count > 0)
                    .Select(c => new
                    {
                        slug = c.Key,
                        nombre = c.Value.Nombre,
                        esPromocion = c.Value.EsPromocion,
                        opciones = c.Value.Opciones.Select(o => new
                        {
                            duracion = o.Duracion,
                            precio = o.Precio,
                            minutos = o.Minutos,
                            paraDos = o.ParaDos
                        })
                    })
            });
        }
    }
}
