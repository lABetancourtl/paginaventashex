using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>Todos los textos para el admin, publicados o no, por grupo y orden.</summary>
public class GetAdminContentPagesUseCase
{
    private readonly IContentPageRepository _repository;

    public GetAdminContentPagesUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ContentPageDto>> ExecuteAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllDtosAsync(cancellationToken);
}
