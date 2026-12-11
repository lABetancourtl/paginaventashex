using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Infrastructure;

public class StoreSettingsRepository : IStoreSettingsRepository
{
    private readonly AppDbContext _context;

    public StoreSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<StoreSettings?> GetAsync(CancellationToken cancellationToken = default)
        => _context.StoreSettings.FirstOrDefaultAsync(s => s.Id == StoreSettings.SingletonId, cancellationToken);

    public async Task AddAsync(StoreSettings settings) => await _context.StoreSettings.AddAsync(settings);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
