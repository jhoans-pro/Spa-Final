using Spa.Interfaces;

namespace Spa.Services
{
    /// <summary>
    /// Tarea en segundo plano: al iniciar la aplicación y luego cada hora
    /// desactiva las promociones cuyo período de vigencia terminó.
    /// Así la campaña pasa a "inactiva" aunque nadie abra el panel de administración.
    /// </summary>
    public class PromocionVigenciaWorker : BackgroundService
    {
        private static readonly TimeSpan Intervalo = TimeSpan.FromHours(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PromocionVigenciaWorker> _logger;

        public PromocionVigenciaWorker(IServiceScopeFactory scopeFactory, ILogger<PromocionVigenciaWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Intervalo);

            do
            {
                try
                {
                    // El DbContext es "scoped": se crea un scope por ejecución
                    using var scope = _scopeFactory.CreateScope();
                    var promociones = scope.ServiceProvider.GetRequiredService<IPromocionService>();

                    int desactivadas = await promociones.DesactivarVencidasAsync(stoppingToken);

                    if (desactivadas > 0)
                        _logger.LogInformation("Promociones vencidas desactivadas: {Cantidad}", desactivadas);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    // Si la BD no responde, no se cae la app: se reintenta en la siguiente vuelta
                    _logger.LogError(ex, "Error al desactivar promociones vencidas.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
