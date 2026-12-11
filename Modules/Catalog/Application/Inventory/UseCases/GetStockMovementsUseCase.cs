using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;

/// <summary>Historial de movimientos de stock, del más reciente al más antiguo.</summary>
public class GetStockMovementsUseCase
{
    private readonly IInventoryRepository _inventory;

    public GetStockMovementsUseCase(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }

    public Task<PagedResultDto<StockMovementResponseDto>> ExecuteAsync(SearchStockMovementsDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Page < 1)
            dto.Page = 1;

        return _inventory.SearchMovementsAsync(dto, cancellationToken);
    }
}
