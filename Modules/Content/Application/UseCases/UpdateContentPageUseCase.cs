using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>
/// Edita un texto. Si cambia de grupo, pasa al final del nuevo grupo.
/// Los textos de sistema no cambian de slug, grupo ni se ocultan.
/// </summary>
public class UpdateContentPageUseCase
{
    private readonly IContentPageRepository _repository;

    public UpdateContentPageUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id, UpdateContentPageDto dto)
    {
        var page = await _repository.GetEntityByIdAsync(id)
            ?? throw new AppException("CONTENT_PAGE_NOT_FOUND", $"No se encontró el texto con Id {id}.", 404);

        try
        {
            if (dto.Group != page.Group)
                page.MoveToGroup(dto.Group, await _repository.GetMaxSortOrderAsync(dto.Group) + 1);

            page.Update(dto.Slug, dto.Title, dto.Body, dto.IsPublished);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new AppException("CONTENT_PAGE_VALIDATION", ex.Message, 400);
        }

        if (await _repository.SlugExistsAsync(page.Slug, excludeId: id))
            throw new AppException("CONTENT_PAGE_SLUG_TAKEN",
                $"Ya existe una página con la dirección '{page.Slug}'.", 409);

        await _repository.SaveChangesAsync();
    }
}
