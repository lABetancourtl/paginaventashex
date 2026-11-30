using System.ComponentModel.DataAnnotations;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;

/// <summary>Ajuste por conteo físico: se indica el stock real y se registra la diferencia.</summary>
public class AdjustStockDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La variante no es válida.")]
    public int VariantId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int RealStock { get; set; }

    [Required(ErrorMessage = "Indica el motivo del ajuste.")]
    [StringLength(500, ErrorMessage = "La nota no puede superar 500 caracteres.")]
    public string Note { get; set; } = string.Empty;
}
