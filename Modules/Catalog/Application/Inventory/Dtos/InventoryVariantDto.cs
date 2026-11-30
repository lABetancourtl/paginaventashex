using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>Fila de la tabla de inventario: una variante con los datos de su producto.</summary>
public class InventoryVariantDto
{
    public int VariantId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public bool ProductIsActive { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public SizeGroup? SizeGroup { get; set; }
    public string? SizeName { get; set; }
    public string? ColorName { get; set; }
    public string? ColorHexCode { get; set; }
    public string Sku { get; set; } = string.Empty;
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastMovementAtUtc { get; set; }
}
