using Spa.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Spa.Tests
{
    /// <summary>Validaciones de formato y tamaño del formulario de registro.</summary>
    public class RegistroClienteTests
    {
        private static RegistroClienteViewModel Valido() => new()
        {
            Dni = "12345678",
            Nombre = "María José",
            Apellido = "Pérez-Rojas",
            Correo = "maria@mail.com",
            Telefono = "987654321",
            Password = "Spa12345",
            ConfirmarPassword = "Spa12345"
        };

        private static List<string> Errores(RegistroClienteViewModel m)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(m, new ValidationContext(m), resultados, validateAllProperties: true);
            return resultados.SelectMany(r => r.MemberNames).ToList();
        }

        [Fact] public void Datos_validos_no_tienen_errores() => Assert.Empty(Errores(Valido()));

        [Theory]
        [InlineData("1234567")]
        [InlineData("123456789")]
        [InlineData("1234ABCD")]
        [InlineData("")]
        public void Dni_invalido(string dni)
        {
            var m = Valido(); m.Dni = dni;
            Assert.Contains(nameof(m.Dni), Errores(m));
        }

        [Theory]
        [InlineData("A")]
        [InlineData("Juan3")]
        [InlineData("Ana@")]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")] // 51 caracteres
        public void Nombre_invalido(string nombre)
        {
            var m = Valido(); m.Nombre = nombre;
            Assert.Contains(nameof(m.Nombre), Errores(m));
        }

        [Theory]
        [InlineData("ana@")]
        [InlineData("ana@mail")]
        [InlineData("ana mail.com")]
        public void Correo_invalido(string correo)
        {
            var m = Valido(); m.Correo = correo;
            Assert.Contains(nameof(m.Correo), Errores(m));
        }

        [Theory]
        [InlineData("Ab1")]           // corta
        [InlineData("abcdefgh")]      // sin número
        [InlineData("12345678")]      // sin letra
        [InlineData("Spa 12345")]     // con espacio
        public void Password_invalida(string password)
        {
            var m = Valido(); m.Password = password; m.ConfirmarPassword = password;
            Assert.Contains(nameof(m.Password), Errores(m));
        }

        [Fact]
        public void Contrasenas_distintas()
        {
            var m = Valido(); m.ConfirmarPassword = "Spa12346";
            Assert.Contains(nameof(m.ConfirmarPassword), Errores(m));
        }

        [Theory]
        [InlineData("87654321")]
        [InlineData("98765432")]
        [InlineData("9876543210")]
        public void Celular_invalido(string telefono)
        {
            var m = Valido(); m.Telefono = telefono;
            Assert.Contains(nameof(m.Telefono), Errores(m));
        }
    }
}
