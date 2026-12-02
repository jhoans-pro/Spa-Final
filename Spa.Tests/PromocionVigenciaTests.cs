using Spa.Models;

namespace Spa.Tests
{
    /// <summary>Transición de estados: Programada → Vigente → Vencida (valores límite).</summary>
    public class PromocionVigenciaTests
    {
        private static readonly DateTime Hoy = new(2026, 11, 20);

        private static Promocion P(int inicioDias, int finDias, bool activa = true) => new()
        {
            FechaInicio = Hoy.AddDays(inicioDias),
            FechaFin = Hoy.AddDays(finDias),
            Activa = activa
        };

        [Fact] public void Termina_hoy_sigue_vigente() => Assert.True(P(-5, 0).EstaVigente(Hoy));
        [Fact] public void Termino_ayer_esta_vencida() => Assert.True(P(-5, -1).EstaVencida(Hoy));
        [Fact] public void Termino_ayer_no_esta_vigente() => Assert.False(P(-5, -1).EstaVigente(Hoy));
        [Fact] public void Empieza_hoy_esta_vigente() => Assert.True(P(0, 10).EstaVigente(Hoy));
        [Fact] public void Empieza_manana_no_esta_vigente() => Assert.False(P(1, 10).EstaVigente(Hoy));
        [Fact] public void Inactiva_no_esta_vigente_aunque_este_en_fechas() => Assert.False(P(-1, 1, activa: false).EstaVigente(Hoy));

        [Theory]
        [InlineData(-5, 10, true, "Vigente")]
        [InlineData(3, 10, true, "Programada")]
        [InlineData(-10, -1, true, "Vencida")]
        [InlineData(-10, -1, false, "Vencida")]
        [InlineData(-1, 5, false, "Inactiva")]
        public void EstadoTexto(int inicio, int fin, bool activa, string esperado)
        {
            Assert.Equal(esperado, P(inicio, fin, activa).EstadoTexto(Hoy));
        }

        [Fact]
        public void Hora_del_dia_no_afecta_la_vigencia()
        {
            var promo = P(-5, 0);
            Assert.True(promo.EstaVigente(Hoy.AddHours(23).AddMinutes(59)));
        }
    }
}
