using System.ComponentModel.DataAnnotations;

namespace Spa.ViewModels
{
    /// <summary>
    /// Datos del formulario de registro de clientes.
    /// Centraliza las reglas de formato y tamaño de cada campo
    /// (se validan en el servidor y en el navegador).
    /// </summary>
    public class RegistroClienteViewModel
    {
        public const int NombreMin = 2;
        public const int NombreMax = 50;
        public const int CorreoMax = 100;
        public const int PasswordMin = 8;
        public const int PasswordMax = 30;

        // Letras (incluye tildes, ñ y ü), espacios simples, apóstrofo y guion. Ej.: "María José", "O'Connor", "Pérez-Rojas"
        public const string PatronNombre = @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü]+(?:[ '\-][A-Za-zÁÉÍÓÚáéíóúÑñÜü]+)*$";

        // Al menos una letra y un número, sin espacios
        public const string PatronPassword = @"^(?=.*[A-Za-z])(?=.*\d)\S+$";

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe contener exactamente 8 números.")]
        [Display(Name = "DNI")]
        public string Dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(NombreMax, MinimumLength = NombreMin,
            ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres.")]
        [RegularExpression(PatronNombre,
            ErrorMessage = "El nombre solo puede contener letras y espacios.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(NombreMax, MinimumLength = NombreMin,
            ErrorMessage = "El apellido debe tener entre {2} y {1} caracteres.")]
        [RegularExpression(PatronNombre,
            ErrorMessage = "El apellido solo puede contener letras y espacios.")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(CorreoMax, ErrorMessage = "El correo no puede superar los {1} caracteres.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$",
            ErrorMessage = "Ingrese un correo válido (ejemplo: usuario@dominio.com).")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El celular es obligatorio.")]
        [RegularExpression(@"^9\d{8}$", ErrorMessage = "Ingresa un celular válido de 9 dígitos que empiece con 9.")]
        [Display(Name = "Celular")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(PasswordMax, MinimumLength = PasswordMin,
            ErrorMessage = "La contraseña debe tener entre {2} y {1} caracteres.")]
        [RegularExpression(PatronPassword,
            ErrorMessage = "La contraseña debe incluir al menos una letra y un número, sin espacios.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme su contraseña.")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
