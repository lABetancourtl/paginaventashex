using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>
/// Sube o baja una página un puesto dentro de su grupo, intercambiando el orden con su vecina.
/// </summary>
public class MoveContentPageUseCase
{
    private readonly IContentPageRepository _repository;

    public MoveContentPageUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id, MoveContentPageDto dto)
    {
        var page = await _repository.GetEntityByIdAsync(id)
            ?? throw new AppException("CONTENT_PAGE_NOT_FOUND", $"No se encontró el texto con Id {id}.", 404);

        var up = dto.Direction == "up";
        var neighbor = await _repository.GetNeighborAsync(page.Group, page.SortOrder, up)
            ?? throw new AppException("CONTENT_PAGE_REORDER_INVALID",
                up ? "La página ya es la primera de su grupo." : "La página ya es la última de su grupo.", 400);

        var original = page.SortOrder;
        page.SetSortOrder(neighbor.SortOrder);
        neighbor.SetSortOrder(original);

        await _repository.SaveChangesAsync();
    }
}
