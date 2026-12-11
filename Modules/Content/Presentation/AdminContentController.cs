using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Content.Presentation;

/// <summary>
/// Edición del contenido de la tienda desde el panel. Solo Admin.
/// </summary>
[Authorize(Roles = "Admin")]
[Route("api/admin/content")]
public class AdminContentController : ApiController
{
    private readonly UpdateStoreSettingsUseCase _updateSettingsUseCase;
    private readonly GetAdminContentPagesUseCase _getPagesUseCase;
    private readonly CreateContentPageUseCase _createPageUseCase;
    private readonly UpdateContentPageUseCase _updatePageUseCase;
    private readonly MoveContentPageUseCase _movePageUseCase;
    private readonly DeleteContentPageUseCase _deletePageUseCase;

    public AdminContentController(
        UpdateStoreSettingsUseCase updateSettingsUseCase,
        GetAdminContentPagesUseCase getPagesUseCase,
        CreateContentPageUseCase createPageUseCase,
        UpdateContentPageUseCase updatePageUseCase,
        MoveContentPageUseCase movePageUseCase,
        DeleteContentPageUseCase deletePageUseCase)
    {
        _updateSettingsUseCase = updateSettingsUseCase;
        _getPagesUseCase = getPagesUseCase;
        _createPageUseCase = createPageUseCase;
        _updatePageUseCase = updatePageUseCase;
        _movePageUseCase = movePageUseCase;
        _deletePageUseCase = deletePageUseCase;
    }

    /// <summary>Reemplaza la configuración de la tienda. Devuelve la configuración guardada.</summary>
    [HttpPut("settings")]
    public async Task<ActionResult<ApiResponse<StoreSettingsDto>>> UpdateSettings(UpdateStoreSettingsDto dto)
    {
        return Success(await _updateSettingsUseCase.ExecuteAsync(dto));
    }

    /// <summary>Todos los textos, publicados o no.</summary>
    [HttpGet("pages")]
    public async Task<ActionResult<ApiResponse<List<ContentPageDto>>>> GetPages(CancellationToken cancellationToken)
    {
        return Success(await _getPagesUseCase.ExecuteAsync(cancellationToken));
    }

    /// <summary>Crea una página del footer al final de su grupo.</summary>
    [HttpPost("pages")]
    public async Task<ActionResult<ApiResponse<int>>> CreatePage(CreateContentPageDto dto)
    {
        return Success(await _createPageUseCase.ExecuteAsync(dto), 201);
    }

    /// <summary>Edita un texto (título, slug, contenido, grupo y si está publicado).</summary>
    [HttpPut("pages/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdatePage(int id, UpdateContentPageDto dto)
    {
        await _updatePageUseCase.ExecuteAsync(id, dto);
        return Success(true);
    }

    /// <summary>Sube o baja una página un puesto dentro de su grupo.</summary>
    [HttpPatch("pages/{id:int}/move")]
    public async Task<ActionResult<ApiResponse<bool>>> MovePage(int id, MoveContentPageDto dto)
    {
        await _movePageUseCase.ExecuteAsync(id, dto);
        return Success(true);
    }

    /// <summary>Borra una página del footer. Los textos de sistema no se borran.</summary>
    [HttpDelete("pages/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeletePage(int id)
    {
        await _deletePageUseCase.ExecuteAsync(id);
        return Success(true);
    }
}
