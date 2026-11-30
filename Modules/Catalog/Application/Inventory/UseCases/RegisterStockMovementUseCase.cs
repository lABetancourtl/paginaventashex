using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;

/// <summary>
/// Registra un movimiento manual (entrada de surtido, devolución, baja por desperfecto o pérdida)
/// sobre una o varias variantes. Se aplica todo o nada: si una variante falla, no se guarda ninguna.
/// Ventas, cancelaciones e inventario inicial los genera el sistema y no se permiten aquí.
/// </summary>
public class RegisterStockMovementUseCase
{
    private static readonly StockMovementType[] ManualTypes =
    {
        StockMovementType.Restock,
        StockMovementType.CustomerReturn,
        StockMovementType.Damage,
        StockMovementType.Loss
    };

    private readonly IInventoryRepository _inventory;

    public RegisterStockMovementUseCase(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }

    public async Task<int> ExecuteAsync(RegisterStockMovementDto dto, int usuarioId)
    {
        var type = dto.Type!.Value;

        if (!ManualTypes.Contains(type))
            throw new AppException("INVENTORY_VALIDATION",
                $"El tipo '{type}' no se puede registrar manualmente. " +
                "Usa Restock, CustomerReturn, Damage o Loss; para corregir el conteo usa un ajuste.", 400);

        if ((type is StockMovementType.Damage or StockMovementType.Loss) && string.IsNullOrWhiteSpace(dto.Note))
            throw new AppException("INVENTORY_VALIDATION",
                "Indica en la nota el motivo de la baja.", 400);

        if (dto.Items.GroupBy(i => i.VariantId).Any(g => g.Count() > 1))
            throw new AppException("INVENTORY_VALIDATION",
                "Una variante aparece más de una vez. Suma las cantidades en una sola línea.", 400);

        var variants = (await _inventory.GetVariantsByIdsAsync(dto.Items.Select(i => i.VariantId)))
            .ToDictionary(v => v.Id);

        foreach (var item in dto.Items)
        {
            if (!variants.TryGetValue(item.VariantId, out var variant))
                throw new AppException("VARIANT_NOT_FOUND",
                    $"No se encontró la variante con Id {item.VariantId}.", 404);

            try
            {
                variant.RegisterMovement(type, item.Quantity, dto.Note, usuarioId: usuarioId);
            }
            catch (ArgumentException ex)
            {
                throw new AppException("INVENTORY_VALIDATION", $"SKU {variant.Sku}: {ex.Message}", 400);
            }
        }

        await _inventory.SaveChangesAsync();

        return dto.Items.Count;
    }
}
