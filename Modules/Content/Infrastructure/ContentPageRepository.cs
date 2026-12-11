using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;
using PaginaVentasNet.Api.Modules.Content.Domain;
using PaginaVentasNet.Api.Modules.Content.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Content.Infrastructure;

public class ContentPageRepository : IContentPageRepository
{
    private readonly AppDbContext _context;

    public ContentPageRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<ContentPageDto>> GetAllDtosAsync(CancellationToken cancellationToken = default)
        => _context.ContentPages
            .AsNoTracking()
            .OrderBy(p => p.Group)
            .ThenBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new ContentPageDto
            {
                Id = p.Id,
                Slug = p.Slug,
                Title = p.Title,
                Body = p.Body,
                Group = p.Group,
                SortOrder = p.SortOrder,
                IsPublished = p.IsPublished,
                IsSystem = p.IsSystem,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

    public Task<List<ContentPageLinkDto>> GetPublishedLinksAsync(CancellationToken cancellationToken = default)
        => _context.ContentPages
            .AsNoTracking()
            .Where(p => p.IsPublished && p.Group != ContentGroup.Product)
            .OrderBy(p => p.Group)
            .ThenBy(p => p.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new ContentPageLinkDto { Slug = p.Slug, Title = p.Title, Group = p.Group })
            .ToListAsync(cancellationToken);

    public Task<ContentPageDto?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => _context.ContentPages
            .AsNoTracking()
            .Where(p => p.IsPublished && p.Slug == slug)
            .Select(p => new ContentPageDto
            {
                Id = p.Id,
                Slug = p.Slug,
                Title = p.Title,
                Body = p.Body,
                Group = p.Group,
                SortOrder = p.SortOrder,
                IsPublished = p.IsPublished,
                IsSystem = p.IsSystem,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ContentPage?> GetEntityByIdAsync(int id) => await _context.ContentPages.FindAsync(id);

    public Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        => _context.ContentPages.AnyAsync(p => p.Slug == slug && (excludeId == null || p.Id != excludeId));

    public async Task<int> GetMaxSortOrderAsync(ContentGroup group)
        => await _context.ContentPages.Where(p => p.Group == group).MaxAsync(p => (int?)p.SortOrder) ?? 0;

    public Task<ContentPage?> GetNeighborAsync(ContentGroup group, int sortOrder, bool up)
    {
        var sameGroup = _context.ContentPages.Where(p => p.Group == group);
        return up
            ? sameGroup.Where(p => p.SortOrder < sortOrder).OrderByDescending(p => p.SortOrder).FirstOrDefaultAsync()
            : sameGroup.Where(p => p.SortOrder > sortOrder).OrderBy(p => p.SortOrder).FirstOrDefaultAsync();
    }

    public async Task AddAsync(ContentPage page) => await _context.ContentPages.AddAsync(page);

    public void Remove(ContentPage page) => _context.ContentPages.Remove(page);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
