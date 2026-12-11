using PaginaVentasNet.Api.Modules.Shipping.Domain;

namespace PaginaVentasNet.Api.Modules.Shipping.Application.Ports;

public interface IShippingSettingsRepository
{
    /// <summary>La fila única de envíos, o null si aún no existe.</summary>
    Task<ShippingSettings?> GetAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ShippingSettings settings);
    Task SaveChangesAsync();
}
