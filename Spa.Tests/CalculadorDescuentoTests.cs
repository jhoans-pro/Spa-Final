using Spa.Models;
using Spa.Services;

namespace Spa.Tests
{
    /// <summary>Tabla de decisión del precio: tipo de cliente × unidades.</summary>
    public class CalculadorDescuentoTests
    {
        private static Servicio S(decimal precio) => new() { PrecioBase = precio };

        [Theory]
        [InlineData(90, 1, 90)]
        [InlineData(90, 2, 180)]
        [InlineData(158, 1, 158)]   // "Para dos": se cobra 1 vez
        public void SinDescuento_cobra_precio_por_unidades(decimal precio, int unidades, decimal esperado)
        {
            Assert.Equal(esperado, new SinDescuento().CalcularTotal(S(precio), unidades));
        }

        [Theory]
        [InlineData(90, 1, 76.50)]
        [InlineData(150, 2, 255.00)]
        [InlineData(95, 1, 80.75)]
        [InlineData(33.33, 1, 28.33)]   // redondeo a 2 decimales
        public void DescuentoVIP_aplica_15_por_ciento(decimal precio, int unidades, decimal esperado)
        {
            Assert.Equal(esperado, new DescuentoVIP().CalcularTotal(S(precio), unidades));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Unidades_menores_a_uno_no_se_aceptan(int unidades)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SinDescuento().CalcularTotal(S(50), unidades));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DescuentoVIP().CalcularTotal(S(50), unidades));
        }
    }
}
