using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Catalog.Presentation;

/// <summary>
/// Gestión de inventario: stock de todas las variantes, entradas, bajas, ajustes e historial.
/// El stock solo cambia por movimientos; cada uno queda registrado. Solo Admin.
/// </summary>
[Authorize(Roles = "Admin")]
[Route("api/inventory")]
public class InventoryController : ApiController
{
    private readonly SearchInventoryUseCase _searchInventoryUseCase;
    private readonly RegisterStockMovementUseCase _registerMovementUseCase;
    private readonly AdjustStockUseCase _adjustStockUseCase;
    private readonly GetStockMovementsUseCase _getMovementsUseCase;

    public InventoryController(
        SearchInventoryUseCase searchInventoryUseCase,
        RegisterStockMovementUseCase registerMovementUseCase,
        AdjustStockUseCase adjustStockUseCase,
        GetStockMovementsUseCase getMovementsUseCase)
    {
        _searchInventoryUseCase = searchInventoryUseCase;
        _registerMovementUseCase = registerMovementUseCase;
        _adjustStockUseCase = adjustStockUseCase;
        _getMovementsUseCase = getMovementsUseCase;
    }

    /// <summary>
    /// Tabla de inventario: todas las variantes con su producto y stock.
    /// Filtros: search (nombre o SKU), categoryIds, productId, isActive, outOfStock, maxStock, page.
    /// </summary>
    [HttpGet("variants")]
    public async Task<ActionResult<ApiResponse<PagedResultDto<InventoryVariantDto>>>> GetVariants(
        [FromQuery] SearchInventoryDto dto, CancellationToken cancellationToken)
    {
        var result = await _searchInventoryUseCase.ExecuteAsync(dto, cancellationToken);
        return Success(result);
    }

    /// <summary>
    /// Registra una entrada (Restock, CustomerReturn) o una baja (Damage, Loss) sobre una o
    /// varias variantes. Todo o nada. Devuelve cuántas variantes se movieron.
    /// </summary>
    [HttpPost("movements")]
    public async Task<ActionResult<ApiResponse<int>>> RegisterMovement(RegisterStockMovementDto dto)
    {
        var count = await _registerMovementUseCase.ExecuteAsync(dto, GetUsuarioId());
        return Success(count, 201);
    }

    /// <summary>
    /// Ajuste por conteo físico: se indica el stock real y se registra la diferencia.
    /// Devuelve el nuevo stock.
    /// </summary>
    [HttpPost("adjustments")]
    public async Task<ActionResult<ApiResponse<int>>> Adjust(AdjustStockDto dto)
    {
        var stock = await _adjustStockUseCase.ExecuteAsync(dto, GetUsuarioId());
        return Success(stock, 201);
    }

    /// <summary>
    /// Historial de movimientos, del más reciente al más antiguo.
    /// Filtros: search, variantId, productId, orderId, types, from, to (UTC), page.
    /// </summary>
    [HttpGet("movements")]
    public async Task<ActionResult<ApiResponse<PagedResultDto<StockMovementResponseDto>>>> GetMovements(
        [FromQuery] SearchStockMovementsDto dto, CancellationToken cancellationToken)
    {
        var result = await _getMovementsUseCase.ExecuteAsync(dto, cancellationToken);
        return Success(result);
    }

}
