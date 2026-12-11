namespace PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

/// <summary>
/// robots.txt de la tienda: deja rastrear todo menos el panel, la cuenta y la API, e indica dónde está el sitemap.
/// </summary>
public class GetRobotsTxtUseCase
{
    /// <param name="baseUrl">Dominio sin "/" al final: la línea Sitemap debe ser una URL absoluta.</param>
    public string Execute(string baseUrl) =>
        $"""
        User-agent: *
        Allow: /
        Disallow: /admin/
        Disallow: /cuenta/
        Disallow: /api/

        Sitemap: {baseUrl}/sitemap.xml

        """;
}
