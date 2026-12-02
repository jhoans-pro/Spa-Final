using Spa.Models;

namespace Spa.Interfaces
{
    public interface ICitaService
    {
        /// <param name="cantidadPersonas">Personas que asisten (se guarda en la cita).</param>
        /// <param name="unidadesCobro">
        /// Cuántas veces se cobra el precio base. Normalmente = personas;
        /// en servicios "Para dos" el precio ya es por pareja, así que es 1.
        /// </param>
        Task<Cita> AgendarCitaAsync(
            Cliente cliente,
            Servicio servicio,
            DateTime fecha,
            int cantidadPersonas,
            int unidadesCobro,
            ICalculadorDescuento estrategiaDescuento);
    }
}
