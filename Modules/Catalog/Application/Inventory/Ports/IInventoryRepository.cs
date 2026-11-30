using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Domain;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;

public interface IInventoryRepository
{
    Task<PagedResultDto<InventoryVariantDto>> SearchVariantsAsync(SearchInventoryDto dto);
    Task<PagedResultDto<StockMovementResponseDto>> SearchMovementsAsync(SearchStockMovementsDto dto);
    Task<List<ProductVariant>> GetVariantsByIdsAsync(IEnumerable<int> ids);
    Task<ProductVariant?> GetVariantByIdAsync(int id);
    Task SaveChangesAsync();
}
