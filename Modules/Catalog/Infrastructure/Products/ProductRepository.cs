using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Catalog.Application.Media.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Dtos;

namespace PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Products;

/// <summary> 
/// Implementación del repositorioc (interface IProductRepository) de productos.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Agrega un producto al repositorio.
    /// </summary>
    /// <param name="product">Producto a agregar.</param>
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    /// <summary>
    /// Guarda los cambios realizados en el contexto de la base de datos.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

 

    /// <summary>
    /// Ids de todos los productos visibles en la tienda, ordenados. Lo usa el sitemap.
    /// </summary>
    public async Task<List<int>> GetVisibleIdsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .WhereVisible()
            .OrderBy(p => p.Id)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene un producto por su Id, con la opción de filtrar solo los productos visibles.
    /// </summary>
    /// <param name="id">Id del producto a buscar.</param>
    /// <param name="onlyVisible">Indica si solo se deben incluir productos visibles.</param>
    /// <returns>Datos del producto o null si no existe.</returns>
    public async Task<ProductResponseDto?> GetByIdAsync(int id, bool onlyVisible = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Media.OrderBy(m => m.DisplayOrder))
            .Where(p => p.Id == id);

        if (onlyVisible)
            query = query.WhereVisible();

        return await query
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name,
                DiscountPercent = p.DiscountPercent,
                CatalogMainUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                CatalogHoverUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 2)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                Media = p.Media
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => new ProductMediaResponseDto
                    {
                        Id = m.Id,
                        Url = m.Url,
                        MediaType = m.MediaType,
                        DisplayOrder = m.DisplayOrder
                    })
                    .ToList(),
                InStock = p.Variants.Any(v => v.IsActive && v.Stock > 0),
                Variants = p.Variants
                    .Where(v => !onlyVisible || v.IsActive)
                    .OrderBy(v => v.Size!.SizeGroup)
                    .ThenBy(v => v.Size!.DisplayOrder)
                    .ThenBy(v => v.Color!.Name)
                    .ThenBy(v => v.Id)
                    .Select(v => new ProductVariantResponseDto
                    {
                        Id = v.Id,
                        ProductId = v.ProductId,
                        SizeId = v.SizeId,
                        SizeGroup = v.Size == null ? (SizeGroup?)null : v.Size.SizeGroup,
                        SizeName = v.Size == null ? null : v.Size.Name,
                        ColorId = v.ColorId,
                        ColorName = v.Color == null ? null : v.Color.Name,
                        ColorHexCode = v.Color == null ? null : v.Color.HexCode,
                        Sku = v.Sku,
                        Stock = v.Stock,
                        IsActive = v.IsActive
                    })
                    .ToList(),
                CreatedAtUtc = p.CreatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene una entidad de producto por su Id.
    /// </summary>
    /// <param name="id">Id del producto a buscar.</param>
    /// <returns>Entidad del producto o null si no existe.</returns>
    public async Task<Product?> GetEntityByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <summary>
    /// Indica si el producto se ve en la tienda: activo, y su subcategoría y su categoría principal también.
    /// </summary>
    public async Task<bool> IsVisibleAsync(int productId)
    {
        return await _context.Products
            .WhereVisible()
            .AnyAsync(p => p.Id == productId);
    }

    /// <summary>
    /// Actualiza un producto.
    /// </summary>
    /// <param name="product">Producto a actualizar.</param>
    /// <returns>Tarea que representa la operación de actualización.</returns>
    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Busca productos según los criterios especificados en el DTO de búsqueda.
    /// </summary>
    /// <param name="dto">DTO que contiene los criterios de búsqueda: search, page.</param>
    /// <returns>Resultado paginado de productos que coinciden con los criterios de búsqueda.</returns>
    public async Task<PagedResultDto<ProductResponseDto>> SearchAsync(SearchProductsDto dto, CancellationToken cancellationToken = default)
    {
        const int pageSize = 24;

        var query = _context.Products
            .Include(p => p.Category)
            .WhereVisible()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Category!.Name.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(dto.CategorySlug))
        {
            var slug = dto.CategorySlug.Trim().ToLower();
            query = query.Where(p =>
                p.Category!.Slug == slug ||
                p.Category.ParentCategory!.Slug == slug);
        }

        if (dto.OnSale == true)
            query = query.Where(p => p.DiscountPercent != null);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id) // desempate: con nombres repetidos las páginas no se cruzan
            .Skip((dto.Page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name,
                DiscountPercent = p.DiscountPercent,
                CatalogMainUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                CatalogHoverUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 2)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                CatalogImageUrls = p.Media
                    .Where(m => m.MediaType == MediaType.Image)
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => m.Url)
                    .ToList(),
                InStock = p.Variants.Any(v => v.IsActive && v.Stock > 0),
                Media = new List<ProductMediaResponseDto>(),
                CreatedAtUtc = p.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ProductResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = dto.Page
        };
    }

    /// <summary>
    /// Busca productos según los criterios especificados en el DTO de búsqueda para administradores.   
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<PagedResultDto<ProductResponseDto>> AdminSearchAsync(AdminSearchProductsDto dto, CancellationToken cancellationToken = default)
    {
        const int pageSize = 24;

        if (dto.Page < 1)
            dto.Page = 1;

        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Media)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(search));
        }

        if (dto.CategoryIds != null && dto.CategoryIds.Count > 0)
            query = query.Where(p => dto.CategoryIds.Contains(p.CategoryId));

        if (dto.IsActive.HasValue)
            query = query.Where(p => p.IsActive == dto.IsActive.Value);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id) // desempate: con nombres repetidos las páginas no se cruzan
            .Skip((dto.Page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name,
                DiscountPercent = p.DiscountPercent,
                CatalogMainUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                CatalogHoverUrl = p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 2)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                InStock = p.Variants.Any(v => v.IsActive && v.Stock > 0),
                TotalStock = p.Variants.Where(v => v.IsActive).Sum(v => v.Stock),
                Media = new List<ProductMediaResponseDto>(),
                CreatedAtUtc = p.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ProductResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = dto.Page
        };
    }   


}