namespace Spa.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        public string Dni { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string TipoCliente { get; set; } = "Regular";

        // Para login de clientes registrados
        public string? Correo { get; set; }

        // Hash PBKDF2 (nunca texto plano). Ver Services/PasswordService.cs
        public string? Password { get; set; }

        // Para confirmar o reprogramar citas
        public string? Telefono { get; set; }
    }
}
