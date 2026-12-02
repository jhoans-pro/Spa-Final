using System.ComponentModel.DataAnnotations;

namespace Spa.ViewModels
{
    /// <summary>Formulario público de la Hoja de Reclamación.</summary>
    public class ReclamoViewModel : IValidatableObject
    {
        public static readonly string[] TiposDocumento = { "DNI", "CE", "Pasaporte" };

        [Required(ErrorMessage = "Escribe tus nombres.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Entre {2} y {1} caracteres.")]
        [RegularExpression(RegistroClienteViewModel.PatronNombre, ErrorMessage = "Solo letras y espacios.")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tus apellidos.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Entre {2} y {1} caracteres.")]
        [RegularExpression(RegistroClienteViewModel.PatronNombre, ErrorMessage = "Solo letras y espacios.")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "Elige el tipo de documento.")]
        [Display(Name = "Tipo de documento")]
        public string TipoDocumento { get; set; } = "DNI";

        [Required(ErrorMessage = "Escribe tu número de documento.")]
        [Display(Name = "N.º de documento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tu domicilio.")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Entre {2} y {1} caracteres.")]
        public string Domicilio { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tu celular.")]
        [RegularExpression(@"^9\d{8}$", ErrorMessage = "Celular de 9 dígitos que empiece con 9.")]
        [Display(Name = "Celular")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tu correo: ahí te enviaremos la respuesta.")]
        [StringLength(100)]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", ErrorMessage = "Correo no válido.")]
        public string Correo { get; set; } = string.Empty;

        [Display(Name = "Soy menor de edad")]
        public bool EsMenorDeEdad { get; set; }

        [StringLength(120)]
        [Display(Name = "Padre, madre o apoderado")]
        public string? Apoderado { get; set; }

        [Required]
        [RegularExpression("^(Servicio|Producto)$", ErrorMessage = "Elige Servicio o Producto.")]
        [Display(Name = "Bien contratado")]
        public string TipoBien { get; set; } = "Servicio";

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "Monto entre S/ 0 y S/ 100 000.")]
        [Display(Name = "Monto reclamado (S/)")]
        public decimal? MontoReclamado { get; set; }

        [Required(ErrorMessage = "Indica el servicio o producto.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Entre {2} y {1} caracteres.")]
        [Display(Name = "Descripción del servicio o producto")]
        public string DescripcionBien { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Reclamo|Queja)$", ErrorMessage = "Elige Reclamo o Queja.")]
        public string Tipo { get; set; } = "Reclamo";

        [Required(ErrorMessage = "Describe lo ocurrido.")]
        [StringLength(2000, MinimumLength = 20, ErrorMessage = "Entre {2} y {1} caracteres.")]
        [Display(Name = "Detalle")]
        public string Detalle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Indica qué solicitas.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Entre {2} y {1} caracteres.")]
        [Display(Name = "Pedido")]
        public string Pedido { get; set; } = string.Empty;

        [Display(Name = "Declaración")]
        public bool AceptaDeclaracion { get; set; }

        /// <summary>Campo trampa contra bots (debe llegar vacío).</summary>
        public string? SitioWeb { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!TiposDocumento.Contains(TipoDocumento))
                yield return new ValidationResult("Tipo de documento no válido.", new[] { nameof(TipoDocumento) });
            else if (TipoDocumento == "DNI" && !System.Text.RegularExpressions.Regex.IsMatch(NumeroDocumento ?? "", @"^\d{8}$"))
                yield return new ValidationResult("El DNI debe tener 8 dígitos.", new[] { nameof(NumeroDocumento) });
            else if (TipoDocumento != "DNI" && !System.Text.RegularExpressions.Regex.IsMatch(NumeroDocumento ?? "", @"^[A-Za-z0-9]{8,12}$"))
                yield return new ValidationResult("Documento de 8 a 12 letras o números.", new[] { nameof(NumeroDocumento) });

            if (EsMenorDeEdad && string.IsNullOrWhiteSpace(Apoderado))
                yield return new ValidationResult("Si eres menor de edad, indica el nombre de tu padre, madre o apoderado.", new[] { nameof(Apoderado) });

            if (!AceptaDeclaracion)
                yield return new ValidationResult("Debes aceptar la declaración para enviar la hoja.", new[] { nameof(AceptaDeclaracion) });
        }
    }
}
