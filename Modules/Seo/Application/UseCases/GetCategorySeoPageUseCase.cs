using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.UseCases;
using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;
using PaginaVentasNet.Api.Modules.Seo.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

/// <summary>
/// HTML de la página de una categoría (/categoria/{slug}) con título, descripción y URL canónica.
/// Los textos son los mismos que arma el front (src/pages/CategoryPage.tsx).
/// Si la categoría no existe o no está activa, responde 404 con noindex.
/// </summary>
public class GetCategorySeoPageUseCase
{
    private readonly GetCategoryTreeUseCase _getCategoryTree;
    private readonly IHtmlShellProvider _shell;
    private readonly SeoOptions _options;

    public GetCategorySeoPageUseCase(GetCategoryTreeUseCase getCategoryTree, IHtmlShellProvider shell, SeoOptions options)
    {
        _getCategoryTree = getCategoryTree;
        _shell = shell;
        _options = options;
    }

    /// <param name="slug">Lo que viene en la URL después de /categoria/.</param>
    /// <param name="onSale">true con ?sale=1 (vista de ofertas).</param>
    /// <param name="page">Página del listado (?page=N); 1 si no viene o no es válida.</param>
    public async Task<SeoHtmlResult> ExecuteAsync(
        string slug, bool onSale, int page, CancellationToken cancellationToken = default)
    {
        var shell = await _shell.GetAsync(cancellationToken);
        var tree = await _getCategoryTree.ExecuteAsync(includeInactive: false, cancellationToken);

        var context = FindContext(tree, slug);
        if (context is null)
        {
            var notFound = new SeoPage("Categoría no encontrada", _options.DefaultDescription, Path: null, NoIndex: true);
            return new SeoHtmlResult(SeoHtmlRenderer.Render(shell, notFound, _options), StatusCodes.Status404NotFound);
        }

        var (root, current) = context.Value;
        var isRoot = root.Id == current.Id;
        if (page < 1) page = 1;

        // Cada página del listado es una URL propia (la 1 sin "?page")
        var title = onSale ? $"Sale {current.Name}" : current.Name;
        if (page > 1) title += $" - Página {page}";

        var query = new List<string>();
        if (onSale) query.Add("sale=1");
        if (page > 1) query.Add($"page={page}");
        var path = $"/categoria/{current.Slug}" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);

        var description = onSale
            ? $"Ofertas en {current.Name} para {root.Name}. Envíos a toda Colombia y cambios fáciles."
            : isRoot
                ? $"Compra ropa para {current.Name.ToLowerInvariant()} en {_options.SiteName}. Envíos a toda Colombia y cambios fáciles."
                : $"Compra {current.Name.ToLowerInvariant()} de {root.Name.ToLowerInvariant()} en {_options.SiteName}. Envíos a toda Colombia y cambios fáciles.";

        var seoPage = new SeoPage(title, description, path);
        return new SeoHtmlResult(SeoHtmlRenderer.Render(shell, seoPage, _options), StatusCodes.Status200OK);
    }

    /// <summary>Busca la categoría por slug y su principal. Dos niveles, igual que el front (categoryTree.ts).</summary>
    private static (CategoryTreeDto Root, CategoryTreeDto Current)? FindContext(List<CategoryTreeDto> tree, string slug)
    {
        foreach (var root in tree)
        {
            if (root.Slug == slug) return (root, root);

            var child = root.Children.FirstOrDefault(c => c.Slug == slug);
            if (child is not null) return (root, child);
        }

        return null;
    }
}
