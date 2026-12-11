using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Shipping.Application.Ports;
using PaginaVentasNet.Api.Modules.Shipping.Domain;

namespace PaginaVentasNet.Api.Modules.Shipping.Infrastructure;

public class ShippingSettingsRepository : IShippingSettingsRepository
{
    private readonly AppDbContext _context;

    public ShippingSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<ShippingSettings?> GetAsync(CancellationToken cancellationToken = default)
        => _context.ShippingSettings.FirstOrDefaultAsync(s => s.Id == ShippingSettings.SingletonId, cancellationToken);

    public async Task AddAsync(ShippingSettings settings) => await _context.ShippingSettings.AddAsync(settings);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
