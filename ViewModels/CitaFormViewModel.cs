namespace Spa.ViewModels
{
    /// <summary>Datos que envía el formulario "Agenda tu cita".</summary>
    public class CitaFormViewModel
    {
        public string? Dni { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Telefono { get; set; }
        public string? Fecha { get; set; }     // yyyy-MM-dd
        public string? Hora { get; set; }      // HH:mm
        public string? Servicio { get; set; }  // slug o promo-db-{id}
        public string? Duracion { get; set; }
        public int CantidadPersonas { get; set; } = 1;
    }

    /// <summary>Opción de precio que se envía al JavaScript del formulario (sale de la BD).</summary>
    public class OpcionPrecio
    {
        public string Duracion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Minutos { get; set; }
        public bool ParaDos { get; set; }
    }

    public class ServicioCatalogo
    {
        public string Nombre { get; set; } = string.Empty;
        public string Imagen { get; set; } = string.Empty;
        public bool EsPromocion { get; set; }
        public List<OpcionPrecio> Opciones { get; set; } = new();
    }
}
