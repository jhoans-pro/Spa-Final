namespace Spa.ViewModels
{
    /// <summary>Una fila del reporte (solo las columnas que se muestran).</summary>
    public class ReporteCitaItem
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public int CantidadPersonas { get; set; }
        public decimal TotalFinal { get; set; }
        public bool Confirmada { get; set; }
    }

    /// <summary>Resumen agrupado por servicio dentro del período.</summary>
    public class ReporteResumenServicio
    {
        public string Servicio { get; set; } = string.Empty;
        public int Citas { get; set; }
        public decimal Total { get; set; }
    }

    public class ReporteCitasViewModel
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public List<ReporteCitaItem> Citas { get; set; } = new();
        public List<ReporteResumenServicio> ResumenPorServicio { get; set; } = new();

        public int TotalCitas => Citas.Count;
        public int TotalPersonas => Citas.Sum(c => c.CantidadPersonas);
        public decimal TotalRecaudado => Citas.Sum(c => c.TotalFinal);

        public string? Error { get; set; }
    }
}
