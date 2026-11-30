using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Domain;

/// <summary>
/// Opción concreta de un producto que el cliente compra: tiene su propio SKU y su propio stock.
/// SizeId y ColorId son opcionales. Un producto sin talla ni color tiene una sola variante con ambos en null.
/// El stock solo cambia mediante movimientos (<see cref="StockMovement"/>), así cada cambio queda en el historial.
/// </summary>
public class ProductVariant
{
    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public int? SizeId { get; private set; }
    public int? ColorId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }

    /// <summary>Token de concurrencia (xmin de PostgreSQL): evita que dos cambios simultáneos pisen el stock.</summary>
    public uint Version { get; private set; }

    public Size? Size { get; private set; }
    public Color? Color { get; private set; }
    public ICollection<StockMovement> Movements { get; private set; } = new List<StockMovement>();

    private ProductVariant() { }

    public static ProductVariant Create(
        int productId,
        int? sizeId,
        int? colorId,
        string sku,
        int stock)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU de la variante es obligatorio.");

        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        var variant = new ProductVariant
        {
            ProductId = productId,
            SizeId = sizeId,
            ColorId = colorId,
            Sku = sku.Trim().ToUpper(),
            IsActive = true
        };

        if (stock > 0)
            variant.RegisterMovement(StockMovementType.InitialStock, stock);

        return variant;
    }

    public void ChangeSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU de la variante es obligatorio.");

        Sku = sku.Trim().ToUpper();
    }

    public void ChangeAttributes(int? sizeId, int? colorId)
    {
        SizeId = sizeId;
        ColorId = colorId;
    }

    /// <summary>
    /// Registra un movimiento de stock. La cantidad siempre se indica en positivo: el tipo
    /// define si suma o resta. No se usa para ajustes por conteo (ver <see cref="AdjustStockTo"/>).
    /// </summary>
    public StockMovement RegisterMovement(
        StockMovementType type,
        int quantity,
        string? note = null,
        int? orderId = null,
        int? usuarioId = null)
    {
        if (type == StockMovementType.Adjustment)
            throw new ArgumentException("Los ajustes se registran indicando el stock real.");

        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero.");

        var delta = IsOutgoing(type) ? -quantity : quantity;

        return Apply(type, delta, note, orderId, usuarioId);
    }

    /// <summary>
    /// Ajusta el stock al valor real contado físicamente y registra la diferencia.
    /// </summary>
    public StockMovement AdjustStockTo(int realStock, string? note, int? usuarioId)
    {
        if (realStock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        var delta = realStock - Stock;

        if (delta == 0)
            throw new ArgumentException($"El stock ya es {Stock}. No hay nada que ajustar.");

        return Apply(StockMovementType.Adjustment, delta, note, null, usuarioId);
    }

    public void ReduceStock(int quantity, int orderId)
    {
        if (quantity > Stock)
            throw new InvalidOperationException("Stock insuficiente.");

        RegisterMovement(StockMovementType.Sale, quantity, orderId: orderId);
    }

    public void RestoreStock(int quantity, int orderId)
    {
        RegisterMovement(StockMovementType.OrderCancellation, quantity, orderId: orderId);
    }

    public static bool IsOutgoing(StockMovementType type) =>
        type is StockMovementType.Sale or StockMovementType.Damage or StockMovementType.Loss;

    private StockMovement Apply(StockMovementType type, int delta, string? note, int? orderId, int? usuarioId)
    {
        var newStock = Stock + delta;

        if (newStock < 0)
            throw new ArgumentException(
                $"Stock insuficiente: hay {Stock} unidades y se intentan sacar {-delta}.");

        Stock = newStock;

        var movement = StockMovement.Create(type, delta, newStock, note, orderId, usuarioId);
        Movements.Add(movement);

        return movement;
    }

    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException("La variante ya está activa.");
        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("La variante ya está desactivada.");
        IsActive = false;
    }
}