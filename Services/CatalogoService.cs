using Microsoft.EntityFrameworkCore;
using Spa.Data;
using Spa.Infrastructure;
using Spa.Interfaces;
using Spa.ViewModels;

namespace Spa.Services
{
    /// <summary>Servicio elegido ya resuelto contra la BD (precio y duración reales).</summary>
    public class OpcionResuelta
    {
        public string Nombre { get; set; } = string.Empty;
        public string Duracion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Minutos { get; set; }
        public bool ParaDos { get; set; }
        public int? PromocionId { get; set; }
    }

    /// <summary>
    /// Catálogo de servicios y promociones vigentes con precios de la BD.
    /// Lo usan el formulario de citas, la página de disponibilidad y el asistente virtual.
    /// </summary>
    public class CatalogoService
    {
        private readonly SpaDbContext _context;
        private readonly IPromocionService _promociones;

        public CatalogoService(SpaDbContext context, IPromocionService promociones)
        {
            _context = context;
            _promociones = promociones;
        }

        public async Task<Dictionary<string, ServicioCatalogo>> ObtenerAsync()
        {
            var servicios = await _context.Servicios.AsNoTracking().ToListAsync();
            var catalogo = new Dictionary<string, ServicioCatalogo>();

            foreach (var (slug, nombre, imagen) in CatalogoServicios.Servicios)
            {
                catalogo[slug] = new ServicioCatalogo
                {
                    Nombre = nombre,
                    Imagen = "/images/" + imagen,
                    Opciones = servicios
                        .Where(s => s.Nombre == nombre)
                        .OrderBy(s => s.PrecioBase)
                        .Select(s => new OpcionPrecio
                        {
                            Duracion = s.Duracion,
                            Precio = s.PrecioBase,
                            Minutos = DuracionServicio.Minutos(s.Duracion),
                            ParaDos = DuracionServicio.EsParaDos(s.Duracion)
                        })
                        .ToList()
                };
            }

            foreach (var p in await _promociones.ObtenerVigentesAsync())
            {
                catalogo[CatalogoServicios.PrefijoPromocion + p.Id] = new ServicioCatalogo
                {
                    Nombre = p.Nombre,
                    Imagen = "/images/" + p.Imagen,
                    EsPromocion = true,
                    Opciones = new List<OpcionPrecio>
                    {
                        new()
                        {
                            Duracion = $"{DuracionServicio.MinutosPromocion} min",
                            Precio = p.Precio,
                            Minutos = DuracionServicio.MinutosPromocion
                        }
                    }
                };
            }

            return catalogo;
        }

        /// <summary>Resuelve servicio + duración contra la BD. Devuelve null si no existe o la promoción no está vigente.</summary>
        public async Task<OpcionResuelta?> ResolverAsync(string? slug, string? duracion)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return null;

            if (slug.StartsWith(CatalogoServicios.PrefijoPromocion))
            {
                if (!int.TryParse(slug.Substring(CatalogoServicios.PrefijoPromocion.Length), out var promoId))
                    return null;

                var promo = await _context.Promociones.AsNoTracking().FirstOrDefaultAsync(p => p.Id == promoId);
                if (promo == null || !promo.EstaVigente(HoraPeru.Hoy))
                    return null;

                return new OpcionResuelta
                {
                    Nombre = promo.Nombre,
                    Duracion = $"{DuracionServicio.MinutosPromocion} min",
                    Precio = promo.Precio,
                    Minutos = DuracionServicio.MinutosPromocion,
                    PromocionId = promo.Id
                };
            }

            var nombre = CatalogoServicios.NombrePorSlug(slug);
            if (nombre == null)
                return null;

            // Coincidencia EXACTA de duración: nunca se cobra "otra" duración por defecto
            var servicio = await _context.Servicios.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Nombre == nombre && s.Duracion == duracion);
            if (servicio == null)
                return null;

            return new OpcionResuelta
            {
                Nombre = servicio.Nombre,
                Duracion = servicio.Duracion,
                Precio = servicio.PrecioBase,
                Minutos = DuracionServicio.Minutos(servicio.Duracion),
                ParaDos = DuracionServicio.EsParaDos(servicio.Duracion)
            };
        }
    }
}
