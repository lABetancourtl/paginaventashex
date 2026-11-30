using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Home.Application.Dtos;

public class HomeSectionItemResponseDto
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public string Url { get; set; } = string.Empty;
    public MediaType MediaType { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Imagen 4:5 o 9:16 para celular (el formato va en la URL: ar_4:5 o ar_9:16). La tienda solo la usa si el banner tiene un único medio.
    /// </summary>
    public string? MobileUrl { get; set; }
}