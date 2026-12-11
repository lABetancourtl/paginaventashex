using System.Globalization;
using System.Text.Json;
using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;
using PaginaVentasNet.Api.Modules.Seo.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

/// <summary>
/// HTML de la página de un producto (/producto/{id}) con título, descripción, vista previa
/// y datos estructurados ya puestos, para los robots que no ejecutan JavaScript.
/// Usa la misma regla de visibilidad que la tienda: si el producto no se ve, responde 404 con noindex.
/// </summary>
public class GetProductSeoPageUseCase
{
    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");

    private readonly GetProductByIdUseCase _getProductById;
    private readonly IHtmlShellProvider _shell;
    private readonly SeoOptions _options;

    public GetProductSeoPageUseCase(GetProductByIdUseCase getProductById, IHtmlShellProvider shell, SeoOptions options)
    {
        _getProductById = getProductById;
        _shell = shell;
        _options = options;
    }

    /// <param name="rawId">Lo que viene en la URL después de /producto/ (puede no ser un número).</param>
    public async Task<SeoHtmlResult> ExecuteAsync(string rawId, CancellationToken cancellationToken = default)
    {
        var shell = await _shell.GetAsync(cancellationToken);

        if (!int.TryParse(rawId, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
            return NotFound(shell);

        ProductResponseDto product;
        try
        {
            product = await _getProductById.ExecuteAsync(id, onlyVisible: true, cancellationToken);
        }
        catch (AppException ex) when (ex.StatusCode == StatusCodes.Status404NotFound)
        {
            return NotFound(shell);
        }

        var images = GetGalleryImages(product);
        var path = $"/producto/{product.Id}";
        var description = string.IsNullOrWhiteSpace(product.Description)
            ? $"{product.Name} en {product.CategoryName}. {product.FinalPrice.ToString("C0", Colombia)}. Envíos a toda Colombia."
            : product.Description;

        var page = new SeoPage(
            Title: product.Name,
            Description: description,
            Path: path,
            ImageUrl: images.FirstOrDefault(),
            Type: "product",
            JsonLd: BuildJsonLd(product, images, path));

        return new SeoHtmlResult(SeoHtmlRenderer.Render(shell, page, _options), StatusCodes.Status200OK);
    }

    private SeoHtmlResult NotFound(string shell)
    {
        var page = new SeoPage("Producto no encontrado", _options.DefaultDescription, Path: null, NoIndex: true);
        return new SeoHtmlResult(SeoHtmlRenderer.Render(shell, page, _options), StatusCodes.Status404NotFound);
    }

    /// <summary>Las imágenes de la galería en orden, o las del catálogo si no hay. Igual que el front.</summary>
    private static List<string> GetGalleryImages(ProductResponseDto product)
    {
        var fromMedia = product.Media
            .Where(m => m.MediaType == MediaType.Image)
            .OrderBy(m => m.DisplayOrder)
            .Select(m => m.Url)
            .ToList();

        if (fromMedia.Count > 0) return fromMedia;

        return new[] { product.CatalogMainUrl, product.CatalogHoverUrl }
            .Where(url => !string.IsNullOrEmpty(url))
            .Select(url => url!)
            .ToList();
    }

    /// <summary>Datos estructurados schema.org del producto: precio y disponibilidad para Google.</summary>
    private string BuildJsonLd(ProductResponseDto product, List<string> images, string path)
    {
        var url = string.IsNullOrEmpty(_options.SiteUrl) ? null : _options.SiteUrl + path;

        var data = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Product",
            ["name"] = product.Name,
            ["description"] = string.IsNullOrWhiteSpace(product.Description)
                ? null
                : SeoHtmlRenderer.ToMetaDescription(product.Description, 5000),
            ["image"] = images.Count > 0 ? images : null,
            ["sku"] = product.Id.ToString(CultureInfo.InvariantCulture),
            ["category"] = product.CategoryName,
            ["url"] = url,
            ["offers"] = WithoutNulls(new Dictionary<string, object?>
            {
                ["@type"] = "Offer",
                ["price"] = product.FinalPrice,
                ["priceCurrency"] = "COP",
                ["availability"] = product.InStock ? "https://schema.org/InStock" : "https://schema.org/OutOfStock",
                ["itemCondition"] = "https://schema.org/NewCondition",
                ["url"] = url,
            }),
        };

        return JsonSerializer.Serialize(WithoutNulls(data));
    }

    // Un Dictionary escribe los null aunque se configure WhenWritingNull: se quitan aquí
    private static Dictionary<string, object?> WithoutNulls(Dictionary<string, object?> data) =>
        data.Where(pair => pair.Value is not null).ToDictionary(pair => pair.Key, pair => pair.Value);
}
