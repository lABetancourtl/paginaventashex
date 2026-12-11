using System.Text;
using System.Xml.Linq;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;

namespace PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

/// <summary>
/// sitemap.xml con las páginas que deben salir en buscadores: inicio, categorías activas y productos visibles.
/// Sin lastmod: los productos no guardan fecha de modificación, y una fecha falsa hace que Google la ignore.
/// </summary>
public class GetSitemapUseCase
{
    private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

    private readonly IProductRepository _products;
    private readonly GetCategoryTreeUseCase _getCategoryTree;

    public GetSitemapUseCase(IProductRepository products, GetCategoryTreeUseCase getCategoryTree)
    {
        _products = products;
        _getCategoryTree = getCategoryTree;
    }

    /// <param name="baseUrl">Dominio sin "/" al final: las URLs del sitemap deben ser absolutas.</param>
    public async Task<string> ExecuteAsync(string baseUrl, CancellationToken cancellationToken = default)
    {
        var tree = await _getCategoryTree.ExecuteAsync(includeInactive: false, cancellationToken);
        var productIds = await _products.GetVisibleIdsAsync(cancellationToken);

        var paths = new List<string> { "/" };
        paths.AddRange(Flatten(tree).Select(c => $"/categoria/{Uri.EscapeDataString(c.Slug)}"));
        paths.AddRange(productIds.Select(id => $"/producto/{id}"));

        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(Ns + "urlset",
                paths.Distinct().Select(path => new XElement(Ns + "url", new XElement(Ns + "loc", baseUrl + path)))));

        var builder = new StringBuilder();
        using (var writer = new Utf8StringWriter(builder))
            document.Save(writer);
        return builder.ToString();
    }

    private static IEnumerable<CategoryTreeDto> Flatten(IEnumerable<CategoryTreeDto> nodes) =>
        nodes.SelectMany(node => new[] { node }.Concat(Flatten(node.Children)));

    // StringWriter declara utf-16 por defecto; el sitemap se envía en utf-8
    private sealed class Utf8StringWriter(StringBuilder builder) : StringWriter(builder)
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
