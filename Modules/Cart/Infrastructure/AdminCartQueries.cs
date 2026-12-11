using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Cart.Infrastructure;

public class AdminCartQueries : IAdminCartQueries
{
    // Debe coincidir con el tamaño de página de PagedResultDto
    private const int PageSize = 24;

    /// <summary>
    /// Subtotal de un item con el precio actual del producto, calculado en SQL.
    /// Replica PriceCalculator.Final: el round(numeric) de PostgreSQL redondea alejándose de cero.
    /// </summary>
    private static readonly Expression<Func<CartItem, decimal>> LineTotal =
        i => (i.Product!.DiscountPercent == null
                 ? i.Product.Price
                 : Math.Round(i.Product.Price - i.Product.Price * i.Product.DiscountPercent.Value / 100m))
             * i.Quantity;

    private readonly AppDbContext _context;

    public AdminCartQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<AdminCartListItemDto>> SearchCartsAsync(AdminSearchCartsDto dto, CancellationToken cancellationToken = default)
    {
        var query = CartsWithUser();

        if (dto.Type == AdminCartTypeFilter.User)
            query = query.Where(x => x.Cart.UsuarioId != null);
        else if (dto.Type == AdminCartTypeFilter.Guest)
            query = query.Where(x => x.Cart.GuestToken != null);

        if (dto.WithItems)
            query = query.Where(x => x.Cart.Items.Any());

        if (dto.InactiveDays.HasValue)
        {
            var cutoff = DateTime.UtcNow.AddDays(-dto.InactiveDays.Value);
            query = query.Where(x => x.Cart.UpdatedAtUtc <= cutoff);
        }

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.Trim().ToLower();
            query = query.Where(x => x.User != null
                && (x.User.Email.ToLower().Contains(search)
                    || (x.User.Nombre != null && x.User.Nombre.ToLower().Contains(search))
                    || (x.User.Apellido != null && x.User.Apellido.ToLower().Contains(search))));
        }

        var rows = ToRows(query);

        rows = dto.SortBy switch
        {
            AdminCartSortBy.Total => rows.OrderByDescending(r => r.Total).ThenByDescending(r => r.Id),
            AdminCartSortBy.Created => rows.OrderByDescending(r => r.CreatedAtUtc).ThenByDescending(r => r.Id),
            _ => rows.OrderByDescending(r => r.UpdatedAtUtc).ThenByDescending(r => r.Id)
        };

        var totalItems = await rows.CountAsync(cancellationToken);

        var page = await rows
            .Skip((dto.Page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AdminCartListItemDto>
        {
            Items = page.Select(r => r.ToDto(new AdminCartListItemDto())).ToList(),
            TotalItems = totalItems,
            Page = dto.Page
        };
    }

    public async Task<AdminCartDetailDto?> GetCartDetailAsync(int cartId, CancellationToken cancellationToken = default)
    {
        var row = await ToRows(CartsWithUser().Where(x => x.Cart.Id == cartId))
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
            return null;

        var detail = row.ToDto(new AdminCartDetailDto());

        detail.Items = await _context.CartItems
            .Where(i => i.CartId == cartId)
            .OrderBy(i => i.CreatedAtUtc)
            .Select(i => new AdminCartItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                VariantId = i.VariantId,
                ProductName = i.Product!.Name,
                ProductImageUrl = i.Product.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                SizeName = i.Variant == null || i.Variant.Size == null ? null : i.Variant.Size.Name,
                ColorName = i.Variant == null || i.Variant.Color == null ? null : i.Variant.Color.Name,
                ColorHexCode = i.Variant == null || i.Variant.Color == null ? null : i.Variant.Color.HexCode,
                Sku = i.Variant == null ? null : i.Variant.Sku,
                ProductPrice = i.Product.Price,
                DiscountPercent = i.Product.DiscountPercent,
                Quantity = i.Quantity,
                CurrentStock = i.Variant == null ? 0 : i.Variant.Stock,
                IsAvailable = i.Variant != null && i.Variant.IsActive
            })
            .ToListAsync(cancellationToken);

        // La visibilidad del producto se resuelve con la regla única del catálogo
        var productIds = detail.Items.Select(i => i.ProductId).Distinct().ToList();
        var visibleProductIds = (await _context.Products
                .WhereVisible()
                .Where(p => productIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync(cancellationToken))
            .ToHashSet();

        foreach (var item in detail.Items)
            item.IsAvailable = item.IsAvailable && visibleProductIds.Contains(item.ProductId);

        return detail;
    }

    public async Task<AdminCartSummaryDto> GetSummaryAsync(int abandonedDays, CancellationToken cancellationToken = default)
    {
        var carts = await _context.Carts
            .Where(c => c.Items.Any())
            .Select(c => new
            {
                IsGuest = c.GuestToken != null,
                c.UpdatedAtUtc,
                Units = c.Items.Sum(i => i.Quantity),
                Total = c.Items.AsQueryable().Sum(LineTotal)
            })
            .ToListAsync(cancellationToken);

        var cutoff = DateTime.UtcNow.AddDays(-abandonedDays);
        var userCarts = carts.Where(c => !c.IsGuest).ToList();
        var guestCarts = carts.Where(c => c.IsGuest).ToList();
        var abandoned = carts.Where(c => c.UpdatedAtUtc < cutoff).ToList();

        static decimal Average(decimal total, int count) =>
            count == 0 ? 0 : Math.Round(total / count, 0, MidpointRounding.AwayFromZero);

        var totalValue = carts.Sum(c => c.Total);
        var userValue = userCarts.Sum(c => c.Total);
        var guestValue = guestCarts.Sum(c => c.Total);

        return new AdminCartSummaryDto
        {
            ActiveCarts = carts.Count,
            UserCarts = userCarts.Count,
            GuestCarts = guestCarts.Count,
            TotalUnits = carts.Sum(c => c.Units),
            TotalValue = totalValue,
            AverageValue = Average(totalValue, carts.Count),
            UserCartsValue = userValue,
            UserCartsAverageValue = Average(userValue, userCarts.Count),
            GuestCartsValue = guestValue,
            GuestCartsAverageValue = Average(guestValue, guestCarts.Count),
            AbandonedDays = abandonedDays,
            AbandonedCarts = abandoned.Count,
            AbandonedValue = abandoned.Sum(c => c.Total)
        };
    }

    public async Task<PagedResultDto<CartDemandItemDto>> GetDemandAsync(AdminSearchCartDemandDto dto, CancellationToken cancellationToken = default)
    {
        // Un carrito tiene a lo sumo un item por variante (índice único), así que Count = carritos
        var demand = _context.CartItems
            .GroupBy(i => i.VariantId)
            .Select(g => new
            {
                VariantId = g.Key,
                CartsCount = g.Count(),
                Units = g.Sum(i => i.Quantity)
            });

        var query = from d in demand
                    join v in _context.ProductVariants on d.VariantId equals v.Id
                    join p in _context.Products on v.ProductId equals p.Id
                    select new { d, v, p };

        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            var search = dto.Search.Trim().ToLower();
            query = query.Where(x => x.p.Name.ToLower().Contains(search) || x.v.Sku.ToLower().Contains(search));
        }

        if (dto.OnlyShortage)
            query = query.Where(x => x.d.Units > x.v.Stock);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.d.Units)
            .ThenBy(x => x.p.Name)
            .ThenBy(x => x.v.Id)
            .Skip((dto.Page - 1) * PageSize)
            .Take(PageSize)
            .Select(x => new CartDemandItemDto
            {
                VariantId = x.v.Id,
                ProductId = x.p.Id,
                ProductName = x.p.Name,
                ProductImageUrl = x.p.Media
                    .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                    .Select(m => m.Url)
                    .FirstOrDefault(),
                SizeName = x.v.Size == null ? null : x.v.Size.Name,
                ColorName = x.v.Color == null ? null : x.v.Color.Name,
                Sku = x.v.Sku,
                IsActive = x.v.IsActive,
                CartsCount = x.d.CartsCount,
                UnitsInCarts = x.d.Units,
                CurrentStock = x.v.Stock
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CartDemandItemDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = dto.Page
        };
    }

    /// <summary>Carritos con su usuario (null para los de invitado).</summary>
    private IQueryable<CartWithUser> CartsWithUser()
    {
        return from c in _context.Carts
               join u in _context.Usuarios on c.UsuarioId equals (int?)u.Id into users
               from u in users.DefaultIfEmpty()
               select new CartWithUser { Cart = c, User = u };
    }

    private static IQueryable<CartRow> ToRows(IQueryable<CartWithUser> query)
    {
        return query.Select(x => new CartRow
        {
            Id = x.Cart.Id,
            Type = x.Cart.GuestToken != null ? CartOwnerType.Guest : CartOwnerType.User,
            UsuarioId = x.Cart.UsuarioId,
            Email = x.User == null ? null : x.User.Email,
            Nombre = x.User == null ? null : x.User.Nombre,
            Apellido = x.User == null ? null : x.User.Apellido,
            ItemsCount = x.Cart.Items.Count(),
            Units = x.Cart.Items.Sum(i => i.Quantity),
            Total = x.Cart.Items.AsQueryable().Sum(LineTotal),
            CreatedAtUtc = x.Cart.CreatedAtUtc,
            UpdatedAtUtc = x.Cart.UpdatedAtUtc
        });
    }

    private class CartWithUser
    {
        public ShoppingCart Cart { get; init; } = null!;
        public Identity.Domain.Usuario? User { get; init; }
    }

    private class CartRow
    {
        public int Id { get; init; }
        public CartOwnerType Type { get; init; }
        public int? UsuarioId { get; init; }
        public string? Email { get; init; }
        public string? Nombre { get; init; }
        public string? Apellido { get; init; }
        public int ItemsCount { get; init; }
        public int Units { get; init; }
        public decimal Total { get; init; }
        public DateTime CreatedAtUtc { get; init; }
        public DateTime UpdatedAtUtc { get; init; }

        public T ToDto<T>(T dto) where T : AdminCartListItemDto
        {
            var nombre = string.Join(' ', new[] { Nombre, Apellido }.Where(n => !string.IsNullOrWhiteSpace(n)));

            dto.Id = Id;
            dto.Type = Type;
            dto.UsuarioId = UsuarioId;
            dto.UsuarioEmail = Email;
            dto.UsuarioNombre = nombre.Length > 0 ? nombre : null;
            dto.ItemsCount = ItemsCount;
            dto.Units = Units;
            dto.Total = Total;
            dto.CreatedAtUtc = CreatedAtUtc;
            dto.UpdatedAtUtc = UpdatedAtUtc;
            return dto;
        }
    }
}
