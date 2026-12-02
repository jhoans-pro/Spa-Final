namespace Spa.Models
{
    /// <summary>Mensaje enviado desde el formulario "¿Tienes una consulta? Escríbenos" del footer.</summary>
    public class MensajeContacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
