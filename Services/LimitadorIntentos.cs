using Microsoft.Extensions.Caching.Memory;

namespace Spa.Services
{
    /// <summary>
    /// Protección contra fuerza bruta en los logins: después de 5 intentos fallidos
    /// para el mismo usuario desde la misma IP, se bloquea por 5 minutos.
    /// </summary>
    public class LimitadorIntentos
    {
        public const int MaxIntentos = 5;
        public static readonly TimeSpan Bloqueo = TimeSpan.FromMinutes(5);

        private readonly IMemoryCache _cache;

        public LimitadorIntentos(IMemoryCache cache)
        {
            _cache = cache;
        }

        private static string Clave(string tipo, string usuario, string? ip) =>
            $"login:{tipo}:{usuario.Trim().ToLowerInvariant()}:{ip}";

        public bool EstaBloqueado(string tipo, string usuario, string? ip) =>
            _cache.TryGetValue(Clave(tipo, usuario, ip), out int fallos) && fallos >= MaxIntentos;

        public void RegistrarFallo(string tipo, string usuario, string? ip)
        {
            var clave = Clave(tipo, usuario, ip);
            _cache.TryGetValue(clave, out int fallos);
            _cache.Set(clave, fallos + 1, Bloqueo);
        }

        public void Limpiar(string tipo, string usuario, string? ip) =>
            _cache.Remove(Clave(tipo, usuario, ip));
    }
}
