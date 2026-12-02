using Spa.Models;

namespace Spa.Interfaces
{
    public interface IPromocionService
    {
        Task<List<Promocion>> ObtenerTodasAsync();
        Task<Promocion?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Promocion promocion);
        Task ActualizarAsync(Promocion promocion);
        Task EliminarAsync(int id);

        /// <summary>
        /// Marca como inactivas (Activa = false) las promociones cuya FechaFin ya pasó.
        /// Devuelve cuántas se desactivaron.
        /// </summary>
        Task<int> DesactivarVencidasAsync(CancellationToken ct = default);

        /// <summary>Promociones activas y dentro de su período de vigencia hoy.</summary>
        Task<List<Promocion>> ObtenerVigentesAsync();
    }
}