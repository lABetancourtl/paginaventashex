using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Inventory;

public class InventoryRepository : IInventoryRepository
{
    // Debe coincidir con el tamaño de página de PagedResultDto
    private const int PageSize = 24;

    private readonly AppDbContext _context;

    public InventoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<InventoryVariantDto>> SearchVariantsAsync(SearchInventoryDto dto, CancellationToken cancellationToken = default)
    {
        var query = from v in _context.ProductVariants
                    join p in _context.Products on v.ProductId equals p.Id
                    select new { v, p };

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.Trim().ToLower();
            query = query.Where(x => x.p.Name.ToLower().Contains(search) || x.v.Sku.ToLower().Contains(search));
        }

        if (dto.CategoryIds is { Count: > 0 })
            query = query.Where(x => dto.CategoryIds.Contains(x.p.CategoryId));

        if (dto.ProductId.HasValue)
            query = query.Where(x => x.p.Id == dto.ProductId.Value);

        if (dto.IsActive.HasValue)
            query = query.Where(x => x.v.IsActive == dto.IsActive.Value);

        if (dto.OutOfStock == true)
            query = query.Where(x => x.v.Stock == 0);

        if (dto.MaxStock.HasValue)
            query = query.Where(x => x.v.Stock <= dto.MaxStock.Value);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.p.Name)
            .ThenBy(x => x.v.Size!.SizeGroup)
            .ThenBy(x => x.v.Size!.DisplayOrder)
            .ThenBy(x => x.v.Color!.Name)
            .ThenBy(x => x.v.Id)
            .Skip((dto.Page - 1) * PageSize)
            .Take(PageSize)
            .Select(x => new InventoryVariantDto
            {
                VariantId = x.v.Id,
                ProductId = x.p.Id,
                ProductName = x.p.Name,
                ProductIsActive = x.p.IsActive,
                CategoryId = x.p.CategoryId,
                CategoryName = x.p.Category!.Name,
                SizeGroup = x.v.Size == null ? (SizeGroup?)null : x.v.Size.SizeGroup,
                SizeName = x.v.Size == null ? null : x.v.Size.Name,
                ColorName = x.v.Color == null ? null : x.v.Color.Name,
                ColorHexCode = x.v.Color == null ? null : x.v.Color.HexCode,
                Sku = x.v.Sku,
                Stock = x.v.Stock,
                IsActive = x.v.IsActive,
                LastMovementAtUtc = x.v.Movements.Max(m => (DateTime?)m.CreatedAtUtc)
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<InventoryVariantDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = dto.Page
        };
    }

    public async Task<PagedResultDto<StockMovementResponseDto>> SearchMovementsAsync(SearchStockMovementsDto dto, CancellationToken cancellationToken = default)
    {
        var query = from m in _context.StockMovements
                    join v in _context.ProductVariants on m.VariantId equals v.Id
                    join p in _context.Products on v.ProductId equals p.Id
                    select new { m, v, p };

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.Trim().ToLower();
            query = query.Where(x => x.p.Name.ToLower().Contains(search) || x.v.Sku.ToLower().Contains(search));
        }

        if (dto.VariantId.HasValue)
            query = query.Where(x => x.m.VariantId == dto.VariantId.Value);

        if (dto.ProductId.HasValue)
            query = query.Where(x => x.p.Id == dto.ProductId.Value);

        if (dto.OrderId.HasValue)
            query = query.Where(x => x.m.OrderId == dto.OrderId.Value);

        if (dto.Types is { Count: > 0 })
            query = query.Where(x => dto.Types.Contains(x.m.Type));

        if (dto.From.HasValue)
        {
            var from = DateTime.SpecifyKind(dto.From.Value, DateTimeKind.Utc);
            query = query.Where(x => x.m.CreatedAtUtc >= from);
        }

        if (dto.To.HasValue)
        {
            var to = DateTime.SpecifyKind(dto.To.Value, DateTimeKind.Utc);
            query = query.Where(x => x.m.CreatedAtUtc < to);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.m.CreatedAtUtc)
            .ThenByDescending(x => x.m.Id)
            .Skip((dto.Page - 1) * PageSize)
            .Take(PageSize)
            .Select(x => new StockMovementResponseDto
            {
                Id = x.m.Id,
                VariantId = x.v.Id,
                ProductId = x.p.Id,
                ProductName = x.p.Name,
                SizeName = x.v.Size == null ? null : x.v.Size.Name,
                ColorName = x.v.Color == null ? null : x.v.Color.Name,
                Sku = x.v.Sku,
                Type = x.m.Type,
                Quantity = x.m.Quantity,
                StockAfter = x.m.StockAfter,
                Note = x.m.Note,
                OrderId = x.m.OrderId,
                CreatedByUsuarioId = x.m.CreatedByUsuarioId,
                CreatedByEmail = _context.Usuarios
                    .Where(u => u.Id == x.m.CreatedByUsuarioId)
                    .Select(u => u.Email)
                    .FirstOrDefault(),
                CreatedAtUtc = x.m.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<StockMovementResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = dto.Page
        };
    }

    public async Task<List<ProductVariant>> GetVariantsByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();

        return await _context.ProductVariants
            .Where(v => idList.Contains(v.Id))
            .ToListAsync();
    }

    public async Task<ProductVariant?> GetVariantByIdAsync(int id)
    {
        return await _context.ProductVariants.FindAsync(id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
