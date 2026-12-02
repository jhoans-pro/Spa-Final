using Spa.Models;

namespace Spa.Interfaces
{
    // DIP: Es una abstracción pura. El sistema depende de esta interfaz 
    public interface ICalculadorDescuento
    {
        /// <param name="unidades">Veces que se cobra el precio base (debe ser >= 1).</param>
        decimal CalcularTotal(Servicio servicio, int unidades);
    }
}