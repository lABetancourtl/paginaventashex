using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;

/// <summary>
/// Corrige el stock de una variante al valor contado físicamente y registra la diferencia
/// como un movimiento de tipo Adjustment.
/// </summary>
public class AdjustStockUseCase
{
    private readonly IInventoryRepository _inventory;

    public AdjustStockUseCase(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }

    /// <returns>El nuevo stock de la variante.</returns>
    public async Task<int> ExecuteAsync(AdjustStockDto dto, int usuarioId)
    {
        var variant = await _inventory.GetVariantByIdAsync(dto.VariantId);

        if (variant is null)
            throw new AppException("VARIANT_NOT_FOUND",
                $"No se encontró la variante con Id {dto.VariantId}.", 404);

        try
        {
            variant.AdjustStockTo(dto.RealStock, dto.Note, usuarioId);
        }
        catch (ArgumentException ex)
        {
            throw new AppException("INVENTORY_VALIDATION", ex.Message, 400);
        }

        await _inventory.SaveChangesAsync();

        return variant.Stock;
    }
}
