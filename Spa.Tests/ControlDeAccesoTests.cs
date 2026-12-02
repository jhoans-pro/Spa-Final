using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace Spa.Tests
{
    /// <summary>
    /// DEF-001 (regresión): ninguna ruta de administración debe abrirse sin iniciar sesión.
    /// No necesita MySQL: el filtro [SoloAdmin] corta la petición antes de tocar la base de datos.
    /// </summary>
    public class ControlDeAccesoTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ControlDeAccesoTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(b =>
            {
                b.UseSetting("ConnectionStrings:SpaConnection", "Server=127.0.0.1;Port=1;Database=x;User=x;Password=x;");
                b.ConfigureServices(services =>
                {
                    // Sin la tarea de promociones en segundo plano (no hay BD en las pruebas)
                    var worker = services.Where(d => d.ImplementationType == typeof(Spa.Services.PromocionVigenciaWorker)).ToList();
                    foreach (var d in worker) services.Remove(d);
                });
            });
        }

        private HttpClient Cliente() => _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        [Theory]
        [InlineData("/Administrador/Panel")]
        [InlineData("/Administrador/Promociones")]
        [InlineData("/Administrador/CrearPromocion")]
        [InlineData("/Administrador/EditarPromocion/1")]
        [InlineData("/Cita/ReporteCitas")]
        [InlineData("/Cita/DescargarReporteCsv")]
        public async Task Sin_sesion_redirige_al_login(string url)
        {
            var respuesta = await Cliente().GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.StartsWith("/Administrador/Login", respuesta.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task Eliminar_sin_sesion_no_se_ejecuta()
        {
            var respuesta = await Cliente().PostAsync("/Administrador/EliminarCliente/1", new FormUrlEncodedContent(new Dictionary<string, string>()));
            Assert.NotEqual(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.NotEqual(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        }

        [Theory]
        [InlineData("/Cita/Crear")]
        [InlineData("/Cita/Crear?servicio=masaje-relajante&duracion=60%20min")]
        public async Task Agendar_sin_cuenta_lleva_al_login_de_clientes(string url)
        {
            var respuesta = await Cliente().GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            var destino = respuesta.Headers.Location!.OriginalString;
            Assert.StartsWith("/Cliente/Login", destino);
            Assert.Contains("returnUrl=", destino);   // vuelve a la cita después de entrar
        }

        [Fact]
        public async Task El_libro_de_reclamaciones_es_publico()
        {
            var respuesta = await Cliente().GetAsync("/LibroReclamaciones");
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var html = await respuesta.Content.ReadAsStringAsync();
            Assert.Contains("Hoja de Reclamación", html);
        }

        [Fact]
        public async Task La_bandeja_de_reclamos_exige_admin()
        {
            var respuesta = await Cliente().GetAsync("/Administrador/Reclamos");
            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.StartsWith("/Administrador/Login", respuesta.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task Todas_las_paginas_tienen_pantalla_de_carga()
        {
            foreach (var url in new[] { "/", "/Nosotros/Index", "/Administrador/Login", "/Cliente/Login", "/LibroReclamaciones" })
            {
                var html = await Cliente().GetStringAsync(url);
                Assert.Contains("id=\"preloader\"", html);
                Assert.Contains("animaciones.js", html);
            }
        }

        [Fact]
        public async Task El_login_de_admin_si_es_publico()
        {
            var respuesta = await Cliente().GetAsync("/Administrador/Login");
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task El_menu_publico_no_muestra_Reportes()
        {
            var html = await Cliente().GetStringAsync("/Nosotros/Index");
            Assert.DoesNotContain("ReporteCitas", html);
        }

        [Fact]
        public async Task La_bienvenida_no_muestra_el_boton_Administrador()
        {
            var html = await Cliente().GetStringAsync("/");
            Assert.DoesNotContain("/Administrador/Login", html);
        }

        [Fact]
        public async Task El_controlador_de_prueba_fue_eliminado()
        {
            var respuesta = await Cliente().GetAsync("/Test/CrearCliente");
            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }
    }
}
