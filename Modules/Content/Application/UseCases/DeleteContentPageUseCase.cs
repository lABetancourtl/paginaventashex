using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>Borra una página del footer. Los textos de sistema no se pueden borrar.</summary>
public class DeleteContentPageUseCase
{
    private readonly IContentPageRepository _repository;

    public DeleteContentPageUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id)
    {
        var page = await _repository.GetEntityByIdAsync(id)
            ?? throw new AppException("CONTENT_PAGE_NOT_FOUND", $"No se encontró el texto con Id {id}.", 404);

        try
        {
            page.EnsureDeletable();
        }
        catch (InvalidOperationException ex)
        {
            throw new AppException("CONTENT_PAGE_PROTECTED", ex.Message, 400);
        }

        _repository.Remove(page);
        await _repository.SaveChangesAsync();
    }
}
