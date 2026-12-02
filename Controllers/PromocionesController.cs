
using Microsoft.AspNetCore.Mvc;
using Spa.Interfaces;

namespace Spa.Controllers
{
    public class PromocionesController : Controller
    {
        private readonly IPromocionService _promocionService;

        public PromocionesController(IPromocionService promocionService)
        {
            _promocionService = promocionService;
        }

        public async Task<IActionResult> Index()
        {
            // Solo promociones activas y dentro de su período de vigencia
            var promocionesVigentes = await _promocionService.ObtenerVigentesAsync();

            return View("~/Views/Home/promociones.cshtml", promocionesVigentes);
        }
    }
}