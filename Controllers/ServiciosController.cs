using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spa.Data;

namespace Spa.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly SpaDbContext _context;

        public ServiciosController(SpaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Los precios salen de la BD: la página siempre muestra lo mismo que se cobra al reservar
            var servicios = await _context.Servicios.AsNoTracking().ToListAsync();

            ViewBag.Precios = servicios
                .GroupBy(s => $"{s.Nombre}|{s.Duracion}")
                .ToDictionary(g => g.Key, g => g.First().PrecioBase);

            return View("~/Views/Home/servicios.cshtml");
        }
    }
}
