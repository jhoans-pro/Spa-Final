using Spa.Interfaces;
using Spa.Models;

namespace Spa.Services
{
    // Cumple OCP: Estrategia para Clientes VIP (Aplica 15% de descuento al total)
    public class DescuentoVIP : ICalculadorDescuento
    {
        public const decimal Factor = 0.85m;

        // SRP: Su única responsabilidad es aplicar la fórmula del 15% de descuento para clientes VIP.
        public decimal CalcularTotal(Servicio servicio, int unidades)
        {
            if (unidades < 1) throw new ArgumentOutOfRangeException(nameof(unidades));
            decimal subtotal = servicio.PrecioBase * unidades;
            return Math.Round(subtotal * Factor, 2, MidpointRounding.AwayFromZero);
        }
    }

    // Cumple OCP: Estrategia para Clientes Regulares (Sin descuento)
    public class SinDescuento : ICalculadorDescuento
    {
        // SRP: Su única responsabilidad es calcular el precio regular.
        public decimal CalcularTotal(Servicio servicio, int unidades)
        {
            if (unidades < 1) throw new ArgumentOutOfRangeException(nameof(unidades));
            return Math.Round(servicio.PrecioBase * unidades, 2, MidpointRounding.AwayFromZero);
        }
    }
}
