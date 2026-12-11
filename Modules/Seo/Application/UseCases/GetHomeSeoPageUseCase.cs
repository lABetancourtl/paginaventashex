using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;
using PaginaVentasNet.Api.Modules.Seo.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

/// <summary>HTML de la página de inicio (/) con título, descripción y URL canónica.</summary>
public class GetHomeSeoPageUseCase
{
    private readonly IHtmlShellProvider _shell;
    private readonly SeoOptions _options;

    public GetHomeSeoPageUseCase(IHtmlShellProvider shell, SeoOptions options)
    {
        _shell = shell;
        _options = options;
    }

    public async Task<SeoHtmlResult> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var shell = await _shell.GetAsync(cancellationToken);
        var page = new SeoPage(Title: null, _options.DefaultDescription, Path: "/");
        return new SeoHtmlResult(SeoHtmlRenderer.Render(shell, page, _options), StatusCodes.Status200OK);
    }
}
