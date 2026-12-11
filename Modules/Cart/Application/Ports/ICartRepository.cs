using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Domain;

namespace PaginaVentasNet.Api.Modules.Cart.Application.Ports;

public interface ICartRepository
{
    Task<ShoppingCart?> GetByOwnerAsync(CartOwner owner);
    Task<ShoppingCart?> GetByUsuarioIdAsync(int usuarioId);
    Task<CartResponseDto?> GetCartDtoByOwnerAsync(CartOwner owner, CancellationToken cancellationToken = default);
    Task<CartItem?> GetItemByIdAsync(int itemId);
    Task<CartItem?> GetItemByVariantIdAsync(int cartId, int variantId);
    Task AddAsync(ShoppingCart cart);
    Task AddItemAsync(CartItem item);
    Task RemoveItemAsync(CartItem item);
    Task RemoveAsync(ShoppingCart cart);
    Task ClearItemsAsync(int cartId);
    Task<int> DeleteExpiredGuestCartsAsync(DateTime cutoffUtc);
    Task SaveChangesAsync();
}
