using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Interfaces;
using Spa.Models;

namespace Spa.Services
{
    public class PromocionService : IPromocionService
    {
        private readonly SpaDbContext _context;

        public PromocionService(SpaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Promocion>> ObtenerTodasAsync()
        {
            // Antes de listar, se asegura que las vencidas ya figuren como inactivas
            await DesactivarVencidasAsync();

            return await _context.Promociones
                .AsNoTracking()
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync();
        }

        public async Task<List<Promocion>> ObtenerVigentesAsync()
        {
            // Ruta pública (mucho tráfico): NO se hace UPDATE aquí. El filtro por fechas
            // ya excluye las vencidas, y PromocionVigenciaWorker las marca inactivas cada hora.
            var hoy = HoraPeru.Hoy;
            var manana = hoy.AddDays(1);

            // Filtro aplicado en MySQL (no en memoria)
            return await _context.Promociones
                .AsNoTracking()
                .Where(p =>
                    p.Activa &&
                    p.FechaInicio != null &&
                    p.FechaFin != null &&
                    p.FechaInicio < manana &&   // empezó hoy o antes
                    p.FechaFin >= hoy)          // termina hoy o después
                .OrderBy(p => p.FechaFin)
                .ToListAsync();
        }

        public async Task<int> DesactivarVencidasAsync(CancellationToken ct = default)
        {
            var hoy = HoraPeru.Hoy;

            // Un solo UPDATE en la BD, sin cargar las promociones en memoria:
            // UPDATE promociones SET Activa = 0 WHERE Activa = 1 AND FechaFin < CURDATE()
            return await _context.Promociones
                .Where(p => p.Activa && p.FechaFin != null && p.FechaFin < hoy)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Activa, false), ct);
        }

        public async Task<Promocion?> ObtenerPorIdAsync(int id)
            => await _context.Promociones.FindAsync(id);

        public async Task CrearAsync(Promocion promocion)
        {
            AplicarReglaDeVigencia(promocion);

            _context.Promociones.Add(promocion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Promocion promocion)
        {
            AplicarReglaDeVigencia(promocion);

            _context.Promociones.Update(promocion);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var promo = await _context.Promociones.FindAsync(id);

            if (promo != null)
            {
                _context.Promociones.Remove(promo);
                await _context.SaveChangesAsync();
            }
        }

        // Una promoción cuya fecha de fin ya pasó no puede quedar activa,
        // aunque el administrador marque el check "Promoción activa".
        private static void AplicarReglaDeVigencia(Promocion promocion)
        {
            if (promocion.EstaVencida(HoraPeru.Hoy))
            {
                promocion.Activa = false;
            }
        }
    }
}
