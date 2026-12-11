using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Modules.Seo.Application;
using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;
using PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Seo.Presentation;

/// <summary>
/// Páginas de la tienda con las etiquetas SEO ya puestas en el HTML, robots.txt y sitemap.xml.
/// nginx envía aquí /, /producto/... y /categoria/... (ver deploy/nginx.conf.example en el front).
/// No usa ApiResponse: responde HTML, XML o texto tal cual.
/// </summary>
[AllowAnonymous]
[ApiExplorerSettings(IgnoreApi = true)]
public class SeoController : ControllerBase
{
    // Cache corta: un cambio de precio o de nombre se ve en pocos minutos
    private const string CacheControl = "public, max-age=300";

    private readonly SeoOptions _options;

    public SeoController(SeoOptions options)
    {
        _options = options;
    }

    [HttpGet("seo/inicio")]
    public async Task<IActionResult> Home([FromServices] GetHomeSeoPageUseCase useCase, CancellationToken cancellationToken)
        => Html(await useCase.ExecuteAsync(cancellationToken));

    // {**id}: también llega aquí /producto/abc o /producto/12/x, que responden 404 con la tienda
    [HttpGet("seo/producto/{**id}")]
    public async Task<IActionResult> Product(
        string id, [FromServices] GetProductSeoPageUseCase useCase, CancellationToken cancellationToken)
        => Html(await useCase.ExecuteAsync(id, cancellationToken));

    [HttpGet("seo/categoria/{**slug}")]
    public async Task<IActionResult> Category(
        string slug,
        [FromQuery] string? sale,
        [FromQuery] string? page,
        [FromServices] GetCategorySeoPageUseCase useCase,
        CancellationToken cancellationToken)
    {
        var pageNumber = int.TryParse(page, out var parsed) ? parsed : 1;
        return Html(await useCase.ExecuteAsync(slug, sale == "1", pageNumber, cancellationToken));
    }

    [HttpGet("sitemap.xml")]
    public async Task<IActionResult> Sitemap([FromServices] GetSitemapUseCase useCase, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = CacheControl;
        return Content(await useCase.ExecuteAsync(BaseUrl(), cancellationToken), "application/xml; charset=utf-8");
    }

    [HttpGet("robots.txt")]
    public IActionResult Robots([FromServices] GetRobotsTxtUseCase useCase)
    {
        Response.Headers.CacheControl = CacheControl;
        return Content(useCase.Execute(BaseUrl()), "text/plain; charset=utf-8");
    }

    private ContentResult Html(SeoHtmlResult result)
    {
        if (result.StatusCode == StatusCodes.Status200OK)
            Response.Headers.CacheControl = CacheControl;

        return new ContentResult
        {
            Content = result.Html,
            ContentType = "text/html; charset=utf-8",
            StatusCode = result.StatusCode,
        };
    }

    // Sin SITE_URL (desarrollo), el dominio de la petición: sitemap y robots necesitan URLs absolutas
    private string BaseUrl() =>
        string.IsNullOrEmpty(_options.SiteUrl) ? $"{Request.Scheme}://{Request.Host}" : _options.SiteUrl;
}
