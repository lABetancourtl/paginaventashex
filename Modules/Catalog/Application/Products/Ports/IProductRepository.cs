using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Domain;

namespace PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;

/// <summary> 
/// Interfaz que define las operaciones de acceso a datos para la entidad Product.
/// </summary>
public interface IProductRepository
{
    Task AddAsync(Product product);
    Task SaveChangesAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id, bool onlyVisible = false, CancellationToken cancellationToken = default);       
    Task<bool> IsVisibleAsync(int productId);
    Task UpdateAsync(Product product);
    Task<Product?> GetEntityByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<ProductResponseDto>> SearchAsync(SearchProductsDto dto, CancellationToken cancellationToken = default);
    Task<PagedResultDto<ProductResponseDto>> AdminSearchAsync(AdminSearchProductsDto dto, CancellationToken cancellationToken = default);

    /// <summary>Ids de todos los productos visibles en la tienda (para el sitemap).</summary>
    Task<List<int>> GetVisibleIdsAsync(CancellationToken cancellationToken = default);
}