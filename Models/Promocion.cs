using System.ComponentModel.DataAnnotations;

namespace Spa.Models
{
    public class Promocion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "10000", ErrorMessage = "El precio debe estar entre S/ 1 y S/ 10 000.")]
        public decimal Precio { get; set; }

        // Ruta relativa a wwwroot/images (ej. "promociones/abc.png"). La asigna el sistema al subir la imagen.
        public string Imagen { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inicio")]
        public DateTime? FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de fin")]
        public DateTime? FechaFin { get; set; }

        public bool Activa { get; set; } = true;

        // ── Vigencia (calculado, no se guarda en BD) ──────────────────────

        /// <summary>La promoción ya pasó su fecha de fin (el último día de vigencia es FechaFin completo).</summary>
        public bool EstaVencida(DateTime hoy) =>
            FechaFin.HasValue && FechaFin.Value.Date < hoy.Date;

        /// <summary>Activa y dentro del período [FechaInicio, FechaFin].</summary>
        public bool EstaVigente(DateTime hoy) =>
            Activa &&
            FechaInicio.HasValue && FechaFin.HasValue &&
            FechaInicio.Value.Date <= hoy.Date &&
            FechaFin.Value.Date >= hoy.Date;

        /// <summary>Texto para el panel: Vigente, Programada, Vencida o Inactiva.</summary>
        public string EstadoTexto(DateTime hoy)
        {
            if (EstaVencida(hoy)) return "Vencida";
            if (!Activa) return "Inactiva";
            if (FechaInicio.HasValue && FechaInicio.Value.Date > hoy.Date) return "Programada";
            return "Vigente";
        }
    }
}