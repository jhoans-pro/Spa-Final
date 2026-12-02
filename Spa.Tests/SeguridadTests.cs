using Microsoft.Extensions.Caching.Memory;
using Spa.Infrastructure;
using Spa.Services;

namespace Spa.Tests
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _svc = new();

        [Fact]
        public void El_hash_no_contiene_la_contrasena_y_se_verifica()
        {
            var hash = _svc.Hashear("Spa12345");
            Assert.DoesNotContain("Spa12345", hash);
            Assert.True(PasswordService.EsHash(hash));
            Assert.Equal(ResultadoPassword.Correcta, _svc.Verificar(hash, "Spa12345"));
            Assert.Equal(ResultadoPassword.Incorrecta, _svc.Verificar(hash, "Spa12346"));
        }

        [Fact]
        public void Dos_hash_de_la_misma_contrasena_son_distintos() =>
            Assert.NotEqual(_svc.Hashear("Spa12345"), _svc.Hashear("Spa12345"));

        [Fact]
        public void Contrasena_antigua_en_texto_plano_pide_rehash() =>
            Assert.Equal(ResultadoPassword.CorrectaRequiereRehash, _svc.Verificar("admin123", "admin123"));

        [Fact]
        public void No_se_puede_entrar_escribiendo_el_hash_como_contrasena()
        {
            var hash = _svc.Hashear("Spa12345");
            Assert.Equal(ResultadoPassword.Incorrecta, _svc.Verificar(hash, hash));
        }

        [Fact]
        public void Valores_vacios_son_incorrectos()
        {
            Assert.Equal(ResultadoPassword.Incorrecta, _svc.Verificar(null, "x"));
            Assert.Equal(ResultadoPassword.Incorrecta, _svc.Verificar("x", ""));
        }
    }

    public class LimitadorIntentosTests
    {
        [Fact]
        public void Bloquea_despues_de_5_fallos_y_se_limpia_al_acertar()
        {
            var limitador = new LimitadorIntentos(new MemoryCache(new MemoryCacheOptions()));

            for (int i = 0; i < LimitadorIntentos.MaxIntentos - 1; i++)
                limitador.RegistrarFallo("admin", "admin", "1.1.1.1");
            Assert.False(limitador.EstaBloqueado("admin", "admin", "1.1.1.1"));

            limitador.RegistrarFallo("admin", "admin", "1.1.1.1");
            Assert.True(limitador.EstaBloqueado("admin", "ADMIN", "1.1.1.1"));
            Assert.False(limitador.EstaBloqueado("admin", "admin", "2.2.2.2")); // otra IP

            limitador.Limpiar("admin", "admin", "1.1.1.1");
            Assert.False(limitador.EstaBloqueado("admin", "admin", "1.1.1.1"));
        }
    }

    public class PeriodoReporteTests
    {
        private static readonly DateTime Hoy = new(2026, 11, 20);

        [Fact]
        public void Sin_fechas_toma_el_mes_actual()
        {
            var (ini, fin, err) = PeriodoReporte.Normalizar(null, null, Hoy);
            Assert.Null(err);
            Assert.Equal(new DateTime(2026, 11, 1), ini);
            Assert.Equal(new DateTime(2026, 11, 30), fin);
        }

        [Fact]
        public void Inicio_mayor_que_fin_es_error() =>
            Assert.NotNull(PeriodoReporte.Normalizar(new DateTime(2026, 11, 20), new DateTime(2026, 11, 10), Hoy).Error);

        [Fact]
        public void Mas_de_366_dias_es_error() =>
            Assert.NotNull(PeriodoReporte.Normalizar(new DateTime(2024, 1, 1), new DateTime(2026, 12, 31), Hoy).Error);

        [Fact]
        public void Mismo_dia_es_valido() =>
            Assert.Null(PeriodoReporte.Normalizar(Hoy, Hoy, Hoy).Error);
    }
}
