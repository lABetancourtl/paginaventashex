using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases;

/// <summary>
/// Caso de uso para fusionar el carrito de invitado con el del usuario al iniciar sesión.
/// - Si el usuario no tiene carrito, el carrito de invitado pasa a ser suyo.
/// - Si ya tiene uno, suma las cantidades por variante (sin pasar del stock ni del máximo
///   por item), descarta las variantes que ya no están disponibles y borra el carrito de invitado.
/// Todo se guarda con un solo SaveChanges, así que es atómico.
/// Si el token no corresponde a ningún carrito, no hace nada y retorna el carrito del usuario.
/// </summary>
public class MergeGuestCartUseCase
{
    private const int MaxQuantityPerItem = 100;

    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IProductVariantRepository _variantRepository;

    public MergeGuestCartUseCase(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IProductVariantRepository variantRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _variantRepository = variantRepository;
    }

    public async Task<CartResponseDto> ExecuteAsync(int usuarioId, Guid guestToken)
    {
        var userOwner = CartOwner.ForUser(usuarioId);
        var guestCart = await _cartRepository.GetByOwnerAsync(CartOwner.ForGuest(guestToken));

        if (guestCart is not null)
        {
            var userCart = await _cartRepository.GetByOwnerAsync(userOwner);

            if (userCart is null)
                guestCart.AssignToUser(usuarioId);
            else
                await MergeItemsAsync(guestCart, userCart);

            await _cartRepository.SaveChangesAsync();
        }

        return await _cartRepository.GetCartDtoByOwnerAsync(userOwner) ?? new CartResponseDto();
    }

    private async Task MergeItemsAsync(ShoppingCart guestCart, ShoppingCart userCart)
    {
        var variants = await _variantRepository.GetByIdsWithAttributesAsync(
            guestCart.Items.Select(i => i.VariantId));
        var variantsById = variants.ToDictionary(v => v.Id);

        foreach (var guestItem in guestCart.Items)
        {
            if (!variantsById.TryGetValue(guestItem.VariantId, out var variant)
                || !variant.IsActive
                || !await _productRepository.IsVisibleAsync(variant.ProductId))
                continue;

            var limit = Math.Min(variant.Stock, MaxQuantityPerItem);
            var existing = userCart.Items.FirstOrDefault(i => i.VariantId == guestItem.VariantId);

            if (existing is null)
            {
                var quantity = Math.Min(guestItem.Quantity, limit);

                if (quantity > 0)
                    await _cartRepository.AddItemAsync(
                        CartItem.Create(userCart.Id, variant.ProductId, quantity, variant.Id));
            }
            else
            {
                var quantity = Math.Min(existing.Quantity + guestItem.Quantity, limit);

                // Nunca se reduce lo que el usuario ya tenía en su carrito
                if (quantity > existing.Quantity)
                    existing.UpdateQuantity(quantity);
            }
        }

        userCart.Touch();
        await _cartRepository.RemoveAsync(guestCart);
    }
}
