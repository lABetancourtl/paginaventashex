using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Domain;

namespace PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Categories;

/// <summary> 
/// Repositorio para la gestión de categorías.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary> 
    /// Agrega una nueva categoría.
    /// </summary>
    /// <param name="category">Categoría a agregar.</param>
    /// <returns>Tarea que representa la operación de adición.</returns>
    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    /// <summary>
    /// Verifica si una categoría existe por su slug.
    /// </summary>
    /// <param name="slug">Slug de la categoría a verificar.</param>
    /// <returns>True si la categoría existe, false en caso contrario.</returns>
    public async Task<bool> ExistsBySlugAsync(string slug)
    {
        return await _context.Categories
            .AnyAsync(c => c.Slug == slug);
    }

    /// <summary>
    /// Verifica si existe una categoría con ese slug y si es visible en el catálogo:
    /// ella misma y su categoría padre (si tiene) deben estar activas.
    /// </summary>
    public async Task<bool> ExistsActiveBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .WhereVisible()
            .AnyAsync(c => c.Slug == slug, cancellationToken);
    }

    /// <summary>
    /// Guarda los cambios en la base de datos.
    /// </summary>
    /// <returns>Tarea que representa la operación de guardado.</returns>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Obtiene todas las categorías.
    /// </summary>
    /// <returns>Lista de categorías.</returns>
    public async Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                ParentCategoryId = c.ParentCategoryId,
                IsActive = c.IsActive,
                DisplayOrder = c.DisplayOrder,
                CreatedAtUtc = c.CreatedAtUtc
            })
            .OrderBy(c => c.ParentCategoryId)
            .ThenBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Verifica si una categoría existe por su Id.
    /// </summary>
    /// <param name="id">Id de la categoría a verificar.</param>
    /// <returns>True si la categoría existe, false en caso contrario.</returns>
    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == id);
    }

    /// <summary>
    /// Obtiene una categoría por su Id.
    /// </summary>
    /// <param name="id">Id de la categoría a obtener.</param>
    /// <returns>DTO de la categoría o null si no existe.</returns>
    public async Task<CategoryResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                ParentCategoryId = c.ParentCategoryId,
                IsActive = c.IsActive,
                DisplayOrder = c.DisplayOrder,
                CreatedAtUtc = c.CreatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene una categoría por su Id.
    /// </summary>
    /// <param name="id">Id de la categoría a obtener.</param>
    /// <returns>Entidad de la categoría o null si no existe.</returns>
    public async Task<Category?> GetEntityByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    /// <summary>
    /// Actualiza una categoría.
    /// </summary>
    /// <param name="category">Categoría a actualizar.</param>
    public  Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Obtiene las categorías organizadas en estructura jerárquica.
    /// Con includeInactive = false (tienda pública) solo incluye las activas.
    /// Con includeInactive = true (panel admin) incluye todas, para poder reactivarlas.
    /// </summary>
    public async Task<List<CategoryTreeDto>> GetTreeAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Categories.AsQueryable();

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        // Solo lectura: no hace falta que el contexto rastree las categorías
        var todasLasCategorias = await query
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return todasLasCategorias
            .Where(c => c.ParentCategoryId == null)
            .Select(c => MapToTree(c, todasLasCategorias))
            .ToList();
    }

    /// <summary>
    /// Mapea una categoría y sus hijos recursivamente a CategoryTreeDto.
    /// </summary>
    private static CategoryTreeDto MapToTree(Category category, List<Category> todas)
    {
        return new CategoryTreeDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            ParentCategoryId = category.ParentCategoryId,
            IsActive = category.IsActive,
            DisplayOrder = category.DisplayOrder,
            Children = todas
                .Where(c => c.ParentCategoryId == category.Id)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .Select(c => MapToTree(c, todas))
                .ToList()
        };
    }

    /// <summary>
    /// Retorna el siguiente orden disponible entre las categorías hermanas
    /// (mismo padre; si el padre es null, entre las raíces).
    /// </summary>
    public async Task<int> GetNextDisplayOrderAsync(int? parentCategoryId)
    {
        var maxOrder = await _context.Categories
            .Where(c => c.ParentCategoryId == parentCategoryId)
            .MaxAsync(c => (int?)c.DisplayOrder);

        return (maxOrder ?? 0) + 1;
    }

    /// <summary>
    /// Obtiene la categoría hermana (mismo padre; si es null, entre las raíces)
    /// que ocupa un orden específico. Retorna null si no existe ninguna.
    /// </summary>
    public async Task<Category?> GetSiblingByDisplayOrderAsync(int? parentCategoryId, int displayOrder)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.ParentCategoryId == parentCategoryId
                                && c.DisplayOrder == displayOrder);
    }

}