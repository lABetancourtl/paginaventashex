using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Shipping.Application.Dtos;
using PaginaVentasNet.Api.Modules.Shipping.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Shipping.Presentation;

/// <summary>Reglas de envío para la tienda (envío gratis).</summary>
[AllowAnonymous]
[Route("api/shipping")]
public class ShippingController : ApiController
{
    private readonly GetShippingSettingsUseCase _getSettingsUseCase;

    public ShippingController(GetShippingSettingsUseCase getSettingsUseCase)
    {
        _getSettingsUseCase = getSettingsUseCase;
    }

    /// <summary>Monto desde el que el envío es gratis (null = sin envío gratis).</summary>
    [HttpGet("settings")]
    public async Task<ActionResult<ApiResponse<ShippingSettingsDto>>> GetSettings(CancellationToken cancellationToken)
    {
        return Success(await _getSettingsUseCase.ExecuteAsync(cancellationToken));
    }
}
