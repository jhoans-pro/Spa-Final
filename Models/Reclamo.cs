using Spa.Infrastructure;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spa.Models
{
    /// <summary>Hoja de reclamación del Libro de Reclamaciones virtual (Ley 29571, D.S. 011-2011-PCM).</summary>
    public class Reclamo
    {
        public int Id { get; set; }

        /// <summary>Código secreto para que solo el consumidor vea su constancia.</summary>
        public string Token { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        // 1. Consumidor
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = "DNI";
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Domicilio { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool EsMenorDeEdad { get; set; }
        public string? Apoderado { get; set; }

        // 2. Bien contratado
        public string TipoBien { get; set; } = "Servicio";
        public decimal? MontoReclamado { get; set; }
        public string DescripcionBien { get; set; } = string.Empty;

        // 3. Detalle
        public string Tipo { get; set; } = "Reclamo";   // Reclamo | Queja
        public string Detalle { get; set; } = string.Empty;
        public string Pedido { get; set; } = string.Empty;

        // 4. Atención del proveedor
        public string Estado { get; set; } = EstadoPendiente;
        public string? Respuesta { get; set; }
        public DateTime? FechaRespuesta { get; set; }

        public const string EstadoPendiente = "Pendiente";
        public const string EstadoAtendido = "Atendido";

        [NotMapped]
        public string Codigo => $"{Id:D6}-{Fecha:yyyy}";

        [NotMapped]
        public DateTime FechaLimite => DiasHabiles.Sumar(Fecha, DiasHabiles.PlazoReclamo);

        public bool EstaVencido(DateTime hoy) => Estado == EstadoPendiente && hoy.Date > FechaLimite;
    }
}
