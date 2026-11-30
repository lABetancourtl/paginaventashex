using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>Filtros del historial de movimientos de stock.</summary>
public class SearchStockMovementsDto
{
    /// <summary>Busca en el nombre del producto o en el SKU.</summary>
    public string? Search { get; set; }
    public int? VariantId { get; set; }
    public int? ProductId { get; set; }
    public int? OrderId { get; set; }
    public List<StockMovementType>? Types { get; set; }

    /// <summary>Desde esta fecha (UTC, inclusive).</summary>
    public DateTime? From { get; set; }

    /// <summary>Hasta esta fecha (UTC, exclusiva).</summary>
    public DateTime? To { get; set; }

    public int Page { get; set; } = 1;
}
