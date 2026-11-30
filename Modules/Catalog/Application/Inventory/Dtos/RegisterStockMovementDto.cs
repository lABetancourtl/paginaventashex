using System.ComponentModel.DataAnnotations;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>
/// Movimiento manual de stock sobre una o varias variantes, con el mismo motivo.
/// Ej: llegó surtido de la Camisa Polo Azul Marino: 20 en talla M y 15 en talla L.
/// </summary>
public class RegisterStockMovementDto
{
    /// <summary>Restock, CustomerReturn, Damage o Loss.</summary>
    [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
    public StockMovementType? Type { get; set; }

    [StringLength(500, ErrorMessage = "La nota no puede superar 500 caracteres.")]
    public string? Note { get; set; }

    [Required(ErrorMessage = "Debes indicar al menos una variante.")]
    [MinLength(1, ErrorMessage = "Debes indicar al menos una variante.")]
    public List<StockMovementItemDto> Items { get; set; } = new();
}

public class StockMovementItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La variante no es válida.")]
    public int VariantId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Quantity { get; set; }
}
