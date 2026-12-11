using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.UseCases;

namespace PaginaVentasNet.Api.Modules.Catalog.Presentation;

/// <summary>
/// Administración de las variantes (talla, color y SKU) de un producto. Solo Admin.
/// El stock inicial se indica al crear; después se maneja desde api/inventory.
/// </summary>
[Authorize(Roles = "Admin")]
[Route("api/products/{productId:int}/variants")]
public class ProductVariantController : ApiController
{
    private readonly GetProductVariantsUseCase _getVariantsUseCase;
    private readonly CreateProductVariantUseCase _createVariantUseCase;
    private readonly UpdateProductVariantUseCase _updateVariantUseCase;
    private readonly ChangeProductVariantStatusUseCase _changeStatusUseCase;

    public ProductVariantController(
        GetProductVariantsUseCase getVariantsUseCase,
        CreateProductVariantUseCase createVariantUseCase,
        UpdateProductVariantUseCase updateVariantUseCase,
        ChangeProductVariantStatusUseCase changeStatusUseCase)
    {
        _getVariantsUseCase = getVariantsUseCase;
        _createVariantUseCase = createVariantUseCase;
        _updateVariantUseCase = updateVariantUseCase;
        _changeStatusUseCase = changeStatusUseCase;
    }

    /// <summary>
    /// Lista todas las variantes de un producto, activas o no.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProductVariantResponseDto>>>> GetAll(int productId, CancellationToken cancellationToken)
    {
        var variants = await _getVariantsUseCase.ExecuteAsync(productId, cancellationToken);
        return Success(variants);
    }

    /// <summary>
    /// Agrega una variante al producto. Talla y color son opcionales y deben ser
    /// coherentes con las demás variantes activas.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<int>>> Create(int productId, CreateProductVariantDto dto)
    {
        var id = await _createVariantUseCase.ExecuteAsync(productId, dto);
        return Success(id, 201);
    }

    /// <summary>
    /// Edita el SKU y los atributos de una variante (no el stock). Reemplaza la variante completa: si no se envía sizeId o colorId,
    /// ese atributo queda en null. Los atributos solo cambian si es la única variante del producto.
    /// </summary>
    [HttpPut("{variantId:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        int productId, int variantId, UpdateProductVariantDto dto)
    {
        await _updateVariantUseCase.ExecuteAsync(productId, variantId, dto);
        return Success(true);
    }

    /// <summary>
    /// Activa una variante desactivada.
    /// </summary>
    [HttpPatch("{variantId:int}/activate")]
    public async Task<ActionResult<ApiResponse<bool>>> Activate(int productId, int variantId)
    {
        await _changeStatusUseCase.ActivateAsync(productId, variantId);
        return Success(true);
    }

    /// <summary>
    /// Desactiva una variante. Deja de poder comprarse, pero no se borra.
    /// </summary>
    [HttpPatch("{variantId:int}/deactivate")]
    public async Task<ActionResult<ApiResponse<bool>>> Deactivate(int productId, int variantId)
    {
        await _changeStatusUseCase.DeactivateAsync(productId, variantId);
        return Success(true);
    }
}