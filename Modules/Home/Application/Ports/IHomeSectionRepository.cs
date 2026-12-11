using PaginaVentasNet.Api.Modules.Home.Application.Dtos;
using PaginaVentasNet.Api.Modules.Home.Domain;

namespace PaginaVentasNet.Api.Modules.Home.Application.Ports;

public interface IHomeSectionRepository
{
    Task AddAsync(HomeSection section);
    Task<HomeSection?> GetEntityByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<HomeSectionResponseDto>> GetAllDtosAsync(CancellationToken cancellationToken = default);
    Task<List<HomePageSectionDto>> GetPublicSectionsAsync(CancellationToken cancellationToken = default);
    Task<int> GetNextDisplayOrderAsync();
    Task<HomeSection?> GetByDisplayOrderAsync(int displayOrder);
    Task<List<HomeSection>> GetWithOrderGreaterThanAsync(int displayOrder);
    Task RemoveAsync(HomeSection section);
    Task SaveChangesAsync();
}