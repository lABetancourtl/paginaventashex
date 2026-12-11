using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Data;
using PaginaVentasNet.Api.Modules.Cart.Application;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Cart.Infrastructure;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ShoppingCart?> GetByOwnerAsync(CartOwner owner)
    {
        return await ByOwner(owner)
            .Include(c => c.Items)
            .FirstOrDefaultAsync();
    }

    public Task<ShoppingCart?> GetByUsuarioIdAsync(int usuarioId)
    {
        return GetByOwnerAsync(CartOwner.ForUser(usuarioId));
    }

    public async Task<CartResponseDto?> GetCartDtoByOwnerAsync(CartOwner owner, CancellationToken cancellationToken = default)
    {
        return await ByOwner(owner)
            .Select(c => new CartResponseDto
            {
                Id = c.Id,
                Items = c.Items.Select(i => new CartItemResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    VariantId = i.VariantId,
                    ProductName = i.Product!.Name,
                    ProductImageUrl = i.Product.Media
                        .Where(m => m.MediaType == MediaType.Image && m.DisplayOrder == 1)
                        .Select(m => m.Url)
                        .FirstOrDefault(),
                    SizeName = i.Variant == null || i.Variant.Size == null
                        ? null : i.Variant.Size.Name,
                    ColorName = i.Variant == null || i.Variant.Color == null
                        ? null : i.Variant.Color.Name,
                    ColorHexCode = i.Variant == null || i.Variant.Color == null
                        ? null : i.Variant.Color.HexCode,
                    Sku = i.Variant == null ? null : i.Variant.Sku,
                    ProductPrice = i.Product.Price,
                    DiscountPercent = i.Product.DiscountPercent,
                    Quantity = i.Quantity
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CartItem?> GetItemByIdAsync(int itemId)
    {
        return await _context.CartItems.FindAsync(itemId);
    }

    public async Task<CartItem?> GetItemByVariantIdAsync(int cartId, int variantId)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.VariantId == variantId);
    }

    public async Task AddAsync(ShoppingCart cart)
    {
        await _context.Carts.AddAsync(cart);
    }

    public async Task AddItemAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
    }

    public Task RemoveItemAsync(CartItem item)
    {
        _context.CartItems.Remove(item);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(ShoppingCart cart)
    {
        _context.Carts.Remove(cart);
        return Task.CompletedTask;
    }

    public async Task ClearItemsAsync(int cartId)
    {
        var items = await _context.CartItems
            .Where(i => i.CartId == cartId)
            .ToListAsync();

        _context.CartItems.RemoveRange(items);
    }

    /// <summary>
    /// Borra los carritos de invitado sin actividad desde la fecha indicada.
    /// Los items se borran en cascada en la base de datos.
    /// </summary>
    public async Task<int> DeleteExpiredGuestCartsAsync(DateTime cutoffUtc)
    {
        return await _context.Carts
            .Where(c => c.GuestToken != null && c.UpdatedAtUtc < cutoffUtc)
            .ExecuteDeleteAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    private IQueryable<ShoppingCart> ByOwner(CartOwner owner)
    {
        return owner.IsGuest
            ? _context.Carts.Where(c => c.GuestToken == owner.GuestToken)
            : _context.Carts.Where(c => c.UsuarioId == owner.UsuarioId);
    }
}
