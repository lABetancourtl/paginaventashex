using PaginaVentasNet.Api.Modules.Cart.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Infrastructure;

/// <summary>
/// Servicio en segundo plano que borra una vez al día los carritos de invitado
/// sin actividad durante más de Cart:GuestCartExpirationDays días (por defecto 30).
/// </summary>
public class GuestCartCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromDays(1);
    private const int DefaultExpirationDays = 30;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<GuestCartCleanupService> _logger;
    private readonly int _expirationDays;

    public GuestCartCleanupService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<GuestCartCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _expirationDays = configuration.GetValue("Cart:GuestCartExpirationDays", DefaultExpirationDays);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<ICartRepository>();

                var cutoff = DateTime.UtcNow.AddDays(-_expirationDays);
                var deleted = await repository.DeleteExpiredGuestCartsAsync(cutoff);

                if (deleted > 0)
                    _logger.LogInformation(
                        "Se borraron {Count} carritos de invitado sin actividad desde {Cutoff:u}.",
                        deleted, cutoff);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error al limpiar los carritos de invitado expirados.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
