using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Domain;
using PaginaVentasNet.Api.Modules.Content.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Content.Application.Ports;

public interface IContentPageRepository
{
    Task<List<ContentPageDto>> GetAllDtosAsync(CancellationToken cancellationToken = default);
    Task<List<ContentPageLinkDto>> GetPublishedLinksAsync(CancellationToken cancellationToken = default);
    Task<ContentPageDto?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<ContentPage?> GetEntityByIdAsync(int id);
    Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
    Task<int> GetMaxSortOrderAsync(ContentGroup group);

    /// <summary>La página vecina de su grupo: la anterior (up) o la siguiente (down).</summary>
    Task<ContentPage?> GetNeighborAsync(ContentGroup group, int sortOrder, bool up);

    Task AddAsync(ContentPage page);
    void Remove(ContentPage page);
    Task SaveChangesAsync();
}
