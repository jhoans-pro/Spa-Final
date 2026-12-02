namespace Spa.Infrastructure
{
    /// <summary>
    /// Plazo legal del Libro de Reclamaciones: 15 días hábiles improrrogables,
    /// contados desde el día siguiente al registro. Se excluyen sábados y domingos
    /// (los feriados nacionales no están cargados; se recomienda responder antes).
    /// </summary>
    public static class DiasHabiles
    {
        public const int PlazoReclamo = 15;

        public static DateTime Sumar(DateTime desde, int dias)
        {
            var fecha = desde.Date;
            int contados = 0;
            while (contados < dias)
            {
                fecha = fecha.AddDays(1);
                if (fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday)
                    contados++;
            }
            return fecha;
        }
    }
}
