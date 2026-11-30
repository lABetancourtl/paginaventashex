using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Domain;

/// <summary>
/// Registro inmutable de un cambio en el stock de una variante. La suma de Quantity
/// de todos los movimientos de una variante es igual a su stock actual.
/// Solo se crea desde <see cref="ProductVariant"/>, que es quien mantiene el stock.
/// </summary>
public class StockMovement
{
    public int Id { get; private set; }
    public int VariantId { get; private set; }
    public StockMovementType Type { get; private set; }

    /// <summary>Unidades con signo: positivo entra, negativo sale.</summary>
    public int Quantity { get; private set; }

    /// <summary>Stock de la variante justo después de aplicar el movimiento.</summary>
    public int StockAfter { get; private set; }

    public string? Note { get; private set; }

    /// <summary>Pedido que originó el movimiento (ventas y cancelaciones).</summary>
    public int? OrderId { get; private set; }

    /// <summary>Usuario que registró el movimiento. Null si lo generó el sistema.</summary>
    public int? CreatedByUsuarioId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private StockMovement() { }

    internal static StockMovement Create(
        StockMovementType type,
        int quantity,
        int stockAfter,
        string? note,
        int? orderId,
        int? usuarioId)
    {
        return new StockMovement
        {
            Type = type,
            Quantity = quantity,
            StockAfter = stockAfter,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            OrderId = orderId,
            CreatedByUsuarioId = usuarioId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
