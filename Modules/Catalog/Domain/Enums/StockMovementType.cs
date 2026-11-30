namespace PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

/// <summary>
/// Motivo de un movimiento de stock. Define si el movimiento suma o resta unidades.
/// </summary>
public enum StockMovementType
{
    /// <summary>Stock con el que nace la variante (o el que tenía al activar el historial). Suma.</summary>
    InitialStock,

    /// <summary>Llegó surtido nuevo. Suma.</summary>
    Restock,

    /// <summary>Un cliente devolvió unidades en buen estado. Suma.</summary>
    CustomerReturn,

    /// <summary>Se canceló un pedido y sus unidades vuelven al inventario. Suma.</summary>
    OrderCancellation,

    /// <summary>Unidades vendidas en un pedido. Resta.</summary>
    Sale,

    /// <summary>Baja por desperfecto o daño. Resta.</summary>
    Damage,

    /// <summary>Baja por pérdida o robo. Resta.</summary>
    Loss,

    /// <summary>Corrección por conteo físico. Puede sumar o restar.</summary>
    Adjustment
}
