using Microsoft.AspNetCore.Mvc;

namespace Spa.Controllers
{
    public class HomeController : Controller
    {
        // Views/Home/index.cshtml
        public IActionResult Index()
        {
            return View();
        }

        // Pantalla inicial: Views/Home/bienvenida.cshtml
        public IActionResult Bienvenida()
        {
            return View("bienvenida");
        }

        // Rutas antiguas: redirigen a la página real para no mostrar páginas vacías
        public IActionResult Nosotros() => RedirectToAction("Index", "Nosotros");
        public IActionResult Promociones() => RedirectToAction("Index", "Promociones");
        public IActionResult Servicios() => RedirectToAction("Index", "Servicios");

        // Página de error amigable (500, 404, 403...)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? codigo)
        {
            Response.StatusCode = codigo ?? 500;
            ViewBag.Codigo = codigo ?? 500;
            return View();
        }
    }
}
