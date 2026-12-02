namespace Spa.Infrastructure
{
    /// <summary>Completa y valida el período del reporte de citas.</summary>
    public static class PeriodoReporte
    {
        public const int MaxDias = 366;

        /// <summary>
        /// - sin fechas: mes actual
        /// - solo inicio: desde inicio hasta hoy (o el mismo día si inicio es futuro)
        /// - solo fin: desde el primer día del mes de fin
        /// </summary>
        public static (DateTime Inicio, DateTime Fin, string? Error) Normalizar(
            DateTime? fechaInicio, DateTime? fechaFin, DateTime hoy)
        {
            hoy = hoy.Date;

            DateTime inicio = fechaInicio?.Date
                ?? (fechaFin.HasValue
                    ? new DateTime(fechaFin.Value.Year, fechaFin.Value.Month, 1)
                    : new DateTime(hoy.Year, hoy.Month, 1));

            DateTime fin = fechaFin?.Date
                ?? (fechaInicio.HasValue
                    ? (inicio > hoy ? inicio : hoy)
                    : inicio.AddMonths(1).AddDays(-1));

            if (inicio > fin)
                return (inicio, fin, "La fecha de inicio no puede ser posterior a la fecha de fin.");

            if ((fin - inicio).TotalDays > MaxDias)
                return (inicio, fin, $"El período no puede superar {MaxDias} días.");

            return (inicio, fin, null);
        }
    }
}
