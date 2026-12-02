using Spa.Infrastructure;
using Spa.Models;
using Spa.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Spa.Tests
{
    public class ReclamosTests
    {
        private static ReclamoViewModel Valido() => new()
        {
            Nombres = "Lucía",
            Apellidos = "Torres Díaz",
            TipoDocumento = "DNI",
            NumeroDocumento = "45678912",
            Domicilio = "Av. Brasil 123, Jesús María",
            Telefono = "956789123",
            Correo = "lucia@mail.com",
            TipoBien = "Servicio",
            DescripcionBien = "Masaje relajante 60 min",
            Tipo = "Reclamo",
            Detalle = "La cita empezó 40 minutos tarde y no me avisaron.",
            Pedido = "Reprogramar sin costo.",
            AceptaDeclaracion = true
        };

        private static List<string> Errores(ReclamoViewModel m)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(m, new ValidationContext(m), resultados, validateAllProperties: true);
            return resultados.SelectMany(r => r.MemberNames).ToList();
        }

        [Fact] public void Hoja_valida_no_tiene_errores() => Assert.Empty(Errores(Valido()));

        [Fact]
        public void Sin_aceptar_la_declaracion_no_se_envia()
        {
            var m = Valido(); m.AceptaDeclaracion = false;
            Assert.Contains(nameof(m.AceptaDeclaracion), Errores(m));
        }

        [Fact]
        public void Menor_de_edad_exige_apoderado()
        {
            var m = Valido(); m.EsMenorDeEdad = true;
            Assert.Contains(nameof(m.Apoderado), Errores(m));
            m.Apoderado = "Rosa Díaz";
            Assert.Empty(Errores(m));
        }

        [Theory]
        [InlineData("DNI", "1234567")]
        [InlineData("DNI", "ABC45678")]
        [InlineData("CE", "123")]
        [InlineData("Otro", "12345678")]
        public void Documento_invalido(string tipo, string numero)
        {
            var m = Valido(); m.TipoDocumento = tipo; m.NumeroDocumento = numero;
            Assert.NotEmpty(Errores(m));
        }

        [Fact]
        public void Detalle_muy_corto()
        {
            var m = Valido(); m.Detalle = "Mal servicio";
            Assert.Contains(nameof(m.Detalle), Errores(m));
        }

        [Fact]
        public void Tipo_solo_reclamo_o_queja()
        {
            var m = Valido(); m.Tipo = "Sugerencia";
            Assert.Contains(nameof(m.Tipo), Errores(m));
        }

        // Plazo legal: 15 días hábiles desde el día siguiente (sin sábados ni domingos)
        [Fact]
        public void Plazo_de_15_dias_habiles()
        {
            var viernes = new DateTime(2026, 11, 20, 18, 30, 0);
            Assert.Equal(new DateTime(2026, 12, 11), DiasHabiles.Sumar(viernes, 15));
        }

        [Fact]
        public void Reclamo_pendiente_fuera_de_plazo_esta_vencido()
        {
            var r = new Reclamo { Id = 7, Fecha = new DateTime(2026, 11, 20), Estado = Reclamo.EstadoPendiente };
            Assert.Equal("000007-2026", r.Codigo);
            Assert.False(r.EstaVencido(new DateTime(2026, 12, 11)));
            Assert.True(r.EstaVencido(new DateTime(2026, 12, 12)));

            r.Estado = Reclamo.EstadoAtendido;
            Assert.False(r.EstaVencido(new DateTime(2027, 1, 1)));
        }
    }
}
