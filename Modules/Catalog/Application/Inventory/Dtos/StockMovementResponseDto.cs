using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>Fila del historial de movimientos de stock.</summary>
public class StockMovementResponseDto
{
    public int Id { get; set; }
    public int VariantId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SizeName { get; set; }
    public string? ColorName { get; set; }
    public string Sku { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }

    /// <summary>Con signo: positivo entra, negativo sale.</summary>
    public int Quantity { get; set; }
    public int StockAfter { get; set; }
    public string? Note { get; set; }
    public int? OrderId { get; set; }
    public int? CreatedByUsuarioId { get; set; }
    public string? CreatedByEmail { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
