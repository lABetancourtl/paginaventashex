namespace PaginaVentasNet.Api.Modules.Seo.Application;

/// <summary>Configuración del SEO de la tienda, leída de las variables de entorno.</summary>
public class SeoOptions
{
    /// <summary>
    /// Dominio público sin "/" al final (ej: https://tisoro.com). Vacío en desarrollo:
    /// sin él no se ponen URLs canónicas en el HTML, porque deben ser absolutas.
    /// </summary>
    public string SiteUrl { get; init; } = string.Empty;

    /// <summary>Ruta al index.html del build del front (carpeta dist/).</summary>
    public string FrontendIndexPath { get; init; } = string.Empty;

    public string SiteName { get; init; } = "Tisoro";

    /// <summary>Descripción del inicio y de las páginas sin una propia. Igual que en el front (src/config/site.ts).</summary>
    public string DefaultDescription { get; init; } =
        "Ropa para bebés y niños en Colombia. Envíos a todo el país y cambios fáciles.";

    public static SeoOptions FromEnvironment() => new()
    {
        SiteUrl = (Environment.GetEnvironmentVariable("SITE_URL") ?? string.Empty).TrimEnd('/'),
        FrontendIndexPath = Environment.GetEnvironmentVariable("FRONTEND_INDEX_PATH") ?? string.Empty,
    };
}
