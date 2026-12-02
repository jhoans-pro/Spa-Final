using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Models;
using Spa.Services;
using Spa.ViewModels;
using System.Text.RegularExpressions;

namespace Spa.Controllers
{
    public class ClienteController : Controller
    {
        private const string TipoLogin = "cliente";

        private readonly SpaDbContext _context;
        private readonly PasswordService _passwords;
        private readonly LimitadorIntentos _limitador;

        public ClienteController(SpaDbContext context, PasswordService passwords, LimitadorIntentos limitador)
        {
            _context = context;
            _passwords = passwords;
            _limitador = limitador;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (HttpContext.Session.GetString("ClienteNombre") != null)
                return RedirigirLocal(returnUrl);

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string correo, string password, string? returnUrl)
        {
            // El registro guarda el correo en minúsculas y sin espacios: se busca igual
            correo = (correo ?? string.Empty).Trim().ToLowerInvariant();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            ViewBag.Correo = correo;
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Ingresa tu correo y tu contraseña.";
                return View();
            }

            if (_limitador.EstaBloqueado(TipoLogin, correo, ip))
            {
                ViewBag.Error = $"Demasiados intentos fallidos. Espera {LimitadorIntentos.Bloqueo.TotalMinutes:0} minutos e inténtalo de nuevo.";
                return View();
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Correo == correo);
            var resultado = _passwords.Verificar(cliente?.Password, password);

            if (cliente == null || resultado == ResultadoPassword.Incorrecta)
            {
                _limitador.RegistrarFallo(TipoLogin, correo, ip);
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }

            // Migración automática: si la contraseña estaba en texto plano, se guarda hasheada
            if (resultado == ResultadoPassword.CorrectaRequiereRehash)
            {
                cliente.Password = _passwords.Hashear(password);
                await _context.SaveChangesAsync();
            }

            _limitador.Limpiar(TipoLogin, correo, ip);
            IniciarSesion(cliente);

            return RedirigirLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult Registro(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new RegistroClienteViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroClienteViewModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            // 1) Normalizar antes de validar: quitar espacios sobrantes y unificar el correo.
            model.Dni = (model.Dni ?? string.Empty).Trim();
            model.Nombre = NormalizarEspacios(model.Nombre);
            model.Apellido = NormalizarEspacios(model.Apellido);
            model.Correo = (model.Correo ?? string.Empty).Trim().ToLowerInvariant();
            model.Telefono = (model.Telefono ?? string.Empty).Replace(" ", "").Trim();
            model.Password ??= string.Empty;            // la contraseña NO se recorta
            model.ConfirmarPassword ??= string.Empty;

            // 2) Revalidar con los valores ya normalizados (DataAnnotations del ViewModel).
            ModelState.Clear();
            if (!TryValidateModel(model))
            {
                return View(model);
            }

            // 3) Reglas que dependen de la base de datos.
            var clienteMismoDni = await _context.Clientes.FirstOrDefaultAsync(c => c.Dni == model.Dni);

            if (clienteMismoDni != null && !string.IsNullOrEmpty(clienteMismoDni.Correo))
            {
                ModelState.AddModelError(nameof(model.Dni), "Ya existe una cuenta registrada con este DNI.");
            }

            if (await _context.Clientes.AnyAsync(c => c.Correo == model.Correo))
            {
                ModelState.AddModelError(nameof(model.Correo), "Ya existe una cuenta registrada con este correo.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Cliente cliente;
            if (clienteMismoDni != null)
            {
                // Ya había reservado como invitado: se convierte esa ficha en cuenta (conserva su historial)
                cliente = clienteMismoDni;
                cliente.Nombre = model.Nombre;
                cliente.Apellido = model.Apellido;
            }
            else
            {
                cliente = new Cliente { Dni = model.Dni, Nombre = model.Nombre, Apellido = model.Apellido };
                _context.Clientes.Add(cliente);
            }

            cliente.TipoCliente = "VIP";
            cliente.Correo = model.Correo;
            cliente.Telefono = model.Telefono;
            cliente.Password = _passwords.Hashear(model.Password);

            await _context.SaveChangesAsync();

            IniciarSesion(cliente);
            TempData["Bienvenida"] = $"¡Bienvenido(a), {cliente.Nombre}! Tu cuenta VIP está lista.";
            return RedirigirLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult RecuperarPassword()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("ClienteId");
            HttpContext.Session.Remove("ClienteNombre");
            HttpContext.Session.Remove("ClienteTipo");
            return RedirectToAction("Bienvenida", "Home");
        }

        private void IniciarSesion(Cliente cliente)
        {
            HttpContext.Session.SetInt32("ClienteId", cliente.Id);
            HttpContext.Session.SetString("ClienteNombre", cliente.Nombre);
            HttpContext.Session.SetString("ClienteTipo", cliente.TipoCliente);
        }

        // Solo redirige a direcciones del propio sitio (evita "open redirect")
        private IActionResult RedirigirLocal(string? returnUrl) =>
            !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Home");

        // "  maría   josé " -> "maría josé"
        private static string NormalizarEspacios(string? texto)
            => Regex.Replace((texto ?? string.Empty).Trim(), @"\s+", " ");
    }
}
