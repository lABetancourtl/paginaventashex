using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Content.Presentation;

/// <summary>
/// Contenido público de la tienda: configuración (envío gratis, contacto, redes),
/// enlaces del footer y páginas de texto.
/// </summary>
[AllowAnonymous]
[Route("api/content")]
public class ContentController : ApiController
{
    private readonly GetStoreSettingsUseCase _getSettingsUseCase;
    private readonly GetPublicContentUseCase _getContentUseCase;

    public ContentController(GetStoreSettingsUseCase getSettingsUseCase, GetPublicContentUseCase getContentUseCase)
    {
        _getSettingsUseCase = getSettingsUseCase;
        _getContentUseCase = getContentUseCase;
    }

    /// <summary>Monto de envío gratis, datos de contacto y redes sociales.</summary>
    [HttpGet("settings")]
    public async Task<ActionResult<ApiResponse<StoreSettingsDto>>> GetSettings(CancellationToken cancellationToken)
    {
        return Success(await _getSettingsUseCase.ExecuteAsync(cancellationToken));
    }

    /// <summary>Enlaces del footer: páginas publicadas, por grupo y orden (sin el cuerpo).</summary>
    [HttpGet("pages")]
    public async Task<ActionResult<ApiResponse<List<ContentPageLinkDto>>>> GetLinks(CancellationToken cancellationToken)
    {
        return Success(await _getContentUseCase.GetLinksAsync(cancellationToken));
    }

    /// <summary>Una página publicada por su slug (también las pestañas del producto).</summary>
    [HttpGet("pages/{slug}")]
    public async Task<ActionResult<ApiResponse<ContentPageDto>>> GetPage(string slug, CancellationToken cancellationToken)
    {
        return Success(await _getContentUseCase.GetBySlugAsync(slug, cancellationToken));
    }
}
