using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>
/// Lectura pública de los textos: los enlaces del footer y una página por su slug.
/// Solo devuelve lo publicado.
/// </summary>
public class GetPublicContentUseCase
{
    private readonly IContentPageRepository _repository;

    public GetPublicContentUseCase(IContentPageRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ContentPageLinkDto>> GetLinksAsync(CancellationToken cancellationToken = default)
        => _repository.GetPublishedLinksAsync(cancellationToken);

    public async Task<ContentPageDto> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var page = await _repository.GetPublishedBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        return page ?? throw new AppException("CONTENT_PAGE_NOT_FOUND", "No encontramos esta página.", 404);
    }
}
