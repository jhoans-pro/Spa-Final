using System.Text.RegularExpressions;

namespace Spa.Infrastructure
{
    /// <summary>Interpreta el texto de duración guardado en la tabla Servicios.</summary>
    public static class DuracionServicio
    {
        public const string ParaDos = "Para dos";

        /// <summary>Duración por defecto de faciales ("Individual" / "Para dos").</summary>
        public const int MinutosFacial = 60;

        /// <summary>Duración de las promociones (paquetes).</summary>
        public const int MinutosPromocion = 90;

        public static bool EsParaDos(string? duracion) =>
            string.Equals(duracion?.Trim(), ParaDos, StringComparison.OrdinalIgnoreCase);

        /// <summary>"30 min" → 30, "90 min" → 90, "Individual"/"Para dos" → 60.</summary>
        public static int Minutos(string? duracion)
        {
            var m = Regex.Match(duracion ?? string.Empty, @"\d+");
            return m.Success && int.TryParse(m.Value, out var minutos) && minutos > 0
                ? minutos
                : MinutosFacial;
        }
    }
}
