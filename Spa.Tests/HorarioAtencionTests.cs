using Spa.Infrastructure;

namespace Spa.Tests
{
    /// <summary>Partición de equivalencia y valores límite del horario de atención.</summary>
    public class HorarioAtencionTests
    {
        // Viernes 20/11/2026 08:00
        private static readonly DateTime Ahora = new(2026, 11, 20, 8, 0, 0);
        private static DateTime Lunes(int h, int m) => new(2026, 11, 23, h, m, 0);

        [Fact] public void Dentro_del_horario_es_valido() => Assert.Null(HorarioAtencion.Validar(Lunes(10, 0), 60, Ahora));
        [Fact] public void Antes_de_abrir_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(Lunes(9, 45), 30, Ahora));
        [Fact] public void Termina_exacto_al_cierre_es_valido() => Assert.Null(HorarioAtencion.Validar(Lunes(20, 0), 60, Ahora));
        [Fact] public void Termina_despues_del_cierre_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(Lunes(20, 15), 60, Ahora));
        [Fact] public void Hora_de_cierre_no_es_valida() => Assert.NotNull(HorarioAtencion.Validar(Lunes(21, 0), 30, Ahora));
        // Se atiende de lunes a domingo (el domingo es el día de mayor demanda)
        [Fact] public void Domingo_es_valido() => Assert.Null(HorarioAtencion.Validar(new DateTime(2026, 11, 22, 11, 0, 0), 30, Ahora));
        [Fact] public void Domingo_despues_del_cierre_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(new DateTime(2026, 11, 22, 20, 45, 0), 30, Ahora));
        [Fact] public void Pasado_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(Ahora.AddHours(-1), 30, Ahora));
        [Fact] public void Minuto_fuera_de_intervalo_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(Lunes(11, 10), 30, Ahora));
        [Fact] public void Mas_de_90_dias_no_es_valido() => Assert.NotNull(HorarioAtencion.Validar(Ahora.Date.AddDays(91).AddHours(11), 30, Ahora));

        [Theory]
        [InlineData("30 min", 30)]
        [InlineData("60 min", 60)]
        [InlineData("90 min", 90)]
        [InlineData("Individual", 60)]
        [InlineData("Para dos", 60)]
        [InlineData(null, 60)]
        public void Minutos_de_cada_duracion(string? duracion, int esperado)
        {
            Assert.Equal(esperado, DuracionServicio.Minutos(duracion));
        }

        [Fact] public void Para_dos_se_reconoce() => Assert.True(DuracionServicio.EsParaDos("para dos"));
    }
}
