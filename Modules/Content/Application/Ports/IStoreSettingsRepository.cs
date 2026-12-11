using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Application.Ports;

public interface IStoreSettingsRepository
{
    /// <summary>La fila única de configuración, o null si aún no existe.</summary>
    Task<StoreSettings?> GetAsync(CancellationToken cancellationToken = default);
    Task AddAsync(StoreSettings settings);
    Task SaveChangesAsync();
}
