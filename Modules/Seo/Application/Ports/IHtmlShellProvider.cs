namespace PaginaVentasNet.Api.Modules.Seo.Application.Ports;

/// <summary>
/// Entrega el index.html del front (la "cáscara" de la SPA) sobre el que se ponen las etiquetas SEO.
/// </summary>
public interface IHtmlShellProvider
{
    Task<string> GetAsync(CancellationToken cancellationToken = default);
}
