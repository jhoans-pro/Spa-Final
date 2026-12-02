namespace Spa.Infrastructure
{
    /// <summary>
    /// Fecha y hora oficial del negocio (Lima, UTC-5), sin depender de la zona
    /// horaria del servidor. Si la app se despliega en la nube (normalmente UTC),
    /// las promociones y las citas siguen usando la hora de Perú.
    /// </summary>
    public static class HoraPeru
    {
        private static readonly TimeZoneInfo Zona = ObtenerZona();

        public static DateTime Ahora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zona);

        public static DateTime Hoy => Ahora.Date;

        private static TimeZoneInfo ObtenerZona()
        {
            foreach (var id in new[] { "America/Lima", "SA Pacific Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }

            // Perú no usa horario de verano: UTC-5 fijo
            return TimeZoneInfo.CreateCustomTimeZone("Peru", TimeSpan.FromHours(-5), "Perú", "Perú");
        }
    }
}
