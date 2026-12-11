using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;

/// <summary>Tabla de inventario: todas las variantes de todos los productos, con filtros.</summary>
public class SearchInventoryUseCase
{
    private readonly IInventoryRepository _inventory;

    public SearchInventoryUseCase(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }

    public Task<PagedResultDto<InventoryVariantDto>> ExecuteAsync(SearchInventoryDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Page < 1)
            dto.Page = 1;

        return _inventory.SearchVariantsAsync(dto, cancellationToken);
    }
}
