using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace Spa.Services
{
    public enum ResultadoPassword
    {
        Incorrecta,
        Correcta,
        /// <summary>Correcta, pero estaba guardada con un formato antiguo: hay que volver a hashearla.</summary>
        CorrectaRequiereRehash
    }

    /// <summary>
    /// Hash de contraseñas con PBKDF2 (HMAC-SHA512, 100 000 iteraciones, sal aleatoria),
    /// el mismo algoritmo que usa ASP.NET Core Identity. Nunca se guarda la contraseña en texto plano.
    /// </summary>
    public class PasswordService
    {
        private readonly PasswordHasher<string> _hasher = new();

        public string Hashear(string password) => _hasher.HashPassword(string.Empty, password);

        public ResultadoPassword Verificar(string? guardada, string? ingresada)
        {
            if (string.IsNullOrEmpty(guardada) || string.IsNullOrEmpty(ingresada))
                return ResultadoPassword.Incorrecta;

            if (EsHash(guardada))
            {
                return _hasher.VerifyHashedPassword(string.Empty, guardada, ingresada) switch
                {
                    PasswordVerificationResult.Success => ResultadoPassword.Correcta,
                    PasswordVerificationResult.SuccessRehashNeeded => ResultadoPassword.CorrectaRequiereRehash,
                    _ => ResultadoPassword.Incorrecta
                };
            }

            // Compatibilidad: cuentas antiguas guardadas en texto plano.
            // Si coincide, el controlador la vuelve a guardar ya hasheada (migración automática).
            var a = Encoding.UTF8.GetBytes(guardada);
            var b = Encoding.UTF8.GetBytes(ingresada);
            return CryptographicOperations.FixedTimeEquals(a, b)
                ? ResultadoPassword.CorrectaRequiereRehash
                : ResultadoPassword.Incorrecta;
        }

        /// <summary>Los hash v3 de Identity empiezan con el byte 0x01 + PRF (base64 "AQAAAA").</summary>
        public static bool EsHash(string valor) =>
            valor.Length >= 60 && valor.StartsWith("AQAAAA", StringComparison.Ordinal);
    }
}
