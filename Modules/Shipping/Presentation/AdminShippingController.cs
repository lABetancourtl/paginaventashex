using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Shipping.Application.Dtos;
using PaginaVentasNet.Api.Modules.Shipping.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Shipping.Presentation;

/// <summary>Edición de las reglas de envío desde el panel. Solo Admin.</summary>
[Authorize(Roles = "Admin")]
[Route("api/admin/shipping")]
public class AdminShippingController : ApiController
{
    private readonly UpdateShippingSettingsUseCase _updateSettingsUseCase;

    public AdminShippingController(UpdateShippingSettingsUseCase updateSettingsUseCase)
    {
        _updateSettingsUseCase = updateSettingsUseCase;
    }

    /// <summary>Cambia el monto de envío gratis. Devuelve las reglas guardadas.</summary>
    [HttpPut("settings")]
    public async Task<ActionResult<ApiResponse<ShippingSettingsDto>>> UpdateSettings(UpdateShippingSettingsDto dto)
    {
        return Success(await _updateSettingsUseCase.ExecuteAsync(dto));
    }
}
