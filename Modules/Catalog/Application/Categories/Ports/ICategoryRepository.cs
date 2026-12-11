using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Domain;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Ports;

/// <summary> 
/// Interfaz que define las operaciones de acceso a datos para la entidad Category.
/// </summary>
public interface ICategoryRepository
{
    Task AddAsync(Category category);
    Task<bool> ExistsByIdAsync(int categoryId);
    Task<bool> ExistsBySlugAsync(string slug);
    Task<bool> ExistsActiveBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoryResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Category?> GetEntityByIdAsync(int id);
    Task SaveChangesAsync();
    Task UpdateAsync(Category category);
Task<List<CategoryTreeDto>> GetTreeAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<int> GetNextDisplayOrderAsync(int? parentCategoryId);
    Task<Category?> GetSiblingByDisplayOrderAsync(int? parentCategoryId, int displayOrder);
}