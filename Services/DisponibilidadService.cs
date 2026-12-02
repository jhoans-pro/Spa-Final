using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;

namespace Spa.Services
{
    /// <summary>
    /// Reglas de cruce de horarios:
    /// - un servicio (sala/terapeuta) atiende una cita a la vez;
    /// - un cliente no puede tener dos citas que se superpongan.
    /// </summary>
    public class DisponibilidadService
    {
        private readonly SpaDbContext _context;

        public DisponibilidadService(SpaDbContext context)
        {
            _context = context;
        }

        private record Ocupado(DateTime Inicio, DateTime Fin, string Servicio, int ClienteId);

        private async Task<List<Ocupado>> OcupadosDelDiaAsync(DateTime fecha, string servicio, int clienteId)
        {
            var desde = fecha.Date;
            var hasta = desde.AddDays(1);

            var citas = await _context.Citas
                .AsNoTracking()
                .Where(c => c.FechaHora >= desde && c.FechaHora < hasta &&
                            (c.Servicio.Nombre == servicio || (clienteId != 0 && c.ClienteId == clienteId)))
                .Select(c => new { c.FechaHora, c.Servicio.Nombre, c.Servicio.Duracion, c.ClienteId })
                .ToListAsync();

            return citas
                .Select(c => new Ocupado(c.FechaHora, c.FechaHora.AddMinutes(DuracionServicio.Minutos(c.Duracion)), c.Nombre, c.ClienteId))
                .ToList();
        }

        /// <summary>Devuelve el mensaje de cruce, o null si el horario está libre.</summary>
        public async Task<string?> BuscarCruceAsync(string servicio, DateTime inicio, int minutos, int clienteId)
        {
            var fin = inicio.AddMinutes(minutos);

            foreach (var o in await OcupadosDelDiaAsync(inicio, servicio, clienteId))
            {
                if (!(o.Inicio < fin && inicio < o.Fin)) continue;

                if (clienteId != 0 && o.ClienteId == clienteId)
                    return $"Ya tienes una cita de {o.Servicio} de {o.Inicio:HH:mm} a {o.Fin:HH:mm} ese día.";

                return $"{servicio} está ocupado de {o.Inicio:HH:mm} a {o.Fin:HH:mm}. Elige otro horario.";
            }

            return null;
        }

        /// <summary>Turnos libres (HH:mm) de un día para un servicio y duración.</summary>
        public async Task<List<string>> HorasLibresAsync(string servicio, int minutos, DateTime fecha, int clienteId)
        {
            var ahora = HoraPeru.Ahora;
            var ocupados = await OcupadosDelDiaAsync(fecha, servicio, clienteId);
            var libres = new List<string>();

            for (var t = HorarioAtencion.Apertura; t < HorarioAtencion.Cierre; t = t.Add(TimeSpan.FromMinutes(HorarioAtencion.IntervaloMinutos)))
            {
                var inicio = fecha.Date.Add(t);
                if (HorarioAtencion.Validar(inicio, minutos, ahora) != null) continue;

                var fin = inicio.AddMinutes(minutos);
                if (ocupados.Any(o => o.Inicio < fin && inicio < o.Fin)) continue;

                libres.Add(t.ToString(@"hh\:mm"));
            }

            return libres;
        }
    }
}
