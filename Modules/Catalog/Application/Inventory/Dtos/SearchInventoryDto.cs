namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>Filtros de la tabla de inventario (todas las variantes de todos los productos).</summary>
public class SearchInventoryDto
{
    /// <summary>Busca en el nombre del producto o en el SKU.</summary>
    public string? Search { get; set; }
    public List<int>? CategoryIds { get; set; }
    public int? ProductId { get; set; }
    public bool? IsActive { get; set; }

    /// <summary>Solo variantes con stock en cero.</summary>
    public bool? OutOfStock { get; set; }

    /// <summary>Solo variantes con stock menor o igual a este valor.</summary>
    public int? MaxStock { get; set; }

    public int Page { get; set; } = 1;
}
