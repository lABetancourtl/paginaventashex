using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.UseCases.Admin;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Cart.Presentation;

/// <summary>
/// Consulta de los carritos de compra (de usuarios e invitados) para el panel admin. Solo Admin.
/// Los totales usan el precio actual de cada producto, no el del momento en que se agregó.
/// </summary>
[Authorize(Roles = "Admin")]
[Route("api/admin/carts")]
public class AdminCartController : ApiController
{
    private readonly AdminSearchCartsUseCase _searchCartsUseCase;
    private readonly AdminGetCartDetailUseCase _getCartDetailUseCase;
    private readonly AdminGetCartSummaryUseCase _getCartSummaryUseCase;
    private readonly AdminGetCartDemandUseCase _getCartDemandUseCase;

    public AdminCartController(
        AdminSearchCartsUseCase searchCartsUseCase,
        AdminGetCartDetailUseCase getCartDetailUseCase,
        AdminGetCartSummaryUseCase getCartSummaryUseCase,
        AdminGetCartDemandUseCase getCartDemandUseCase)
    {
        _searchCartsUseCase = searchCartsUseCase;
        _getCartDetailUseCase = getCartDetailUseCase;
        _getCartSummaryUseCase = getCartSummaryUseCase;
        _getCartDemandUseCase = getCartDemandUseCase;
    }

    /// <summary>
    /// Lista paginada de carritos. Filtros: type (All, User, Guest), withItems (por defecto true),
    /// inactiveDays (sin actividad hace al menos N días) y search (email, nombre o apellido del usuario).
    /// Orden: sortBy LastActivity (por defecto), Total o Created; todos descendentes.
    /// </summary>
    [HttpGet]
    public Task<ActionResult<ApiResponse<PagedResultDto<AdminCartListItemDto>>>> Search(
        [FromQuery] AdminSearchCartsDto dto)
        => Run(() => _searchCartsUseCase.ExecuteAsync(dto));

    /// <summary>
    /// Métricas de los carritos con items: cantidad (usuarios vs. invitados), unidades, valor total,
    /// ticket promedio y abandonados (sin actividad hace más de abandonedDays días; por defecto 7, entre 1 y 90).
    /// </summary>
    [HttpGet("summary")]
    public Task<ActionResult<ApiResponse<AdminCartSummaryDto>>> Summary(int? abandonedDays)
        => Run(() => _getCartSummaryUseCase.ExecuteAsync(abandonedDays));

    /// <summary>
    /// Variantes presentes en carritos, de más a menos unidades, frente a su stock actual.
    /// Filtros: search (nombre del producto o SKU) y onlyShortage (más unidades en carritos que stock).
    /// </summary>
    [HttpGet("demand")]
    public Task<ActionResult<ApiResponse<PagedResultDto<CartDemandItemDto>>>> Demand(
        [FromQuery] AdminSearchCartDemandDto dto)
        => Run(() => _getCartDemandUseCase.ExecuteAsync(dto));

    /// <summary>
    /// Detalle de un carrito con sus items, el stock actual de cada variante y si el cliente
    /// podrá comprarlo (IsAvailable, ExceedsStock). 404 CART_NOT_FOUND si no existe.
    /// </summary>
    [HttpGet("{id:int}")]
    public Task<ActionResult<ApiResponse<AdminCartDetailDto>>> Detail(int id)
        => Run(() => _getCartDetailUseCase.ExecuteAsync(id));

    private async Task<ActionResult<ApiResponse<T>>> Run<T>(Func<Task<T>> action)
    {
        try
        {
            return Success(await action());
        }
        catch (AppException ex)
        {
            return Failure<T>(ex.Code, ex.Message, ex.StatusCode);
        }
    }
}
