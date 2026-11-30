using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases;

/// <summary>
/// Caso de uso para agregar una variante de producto al carrito.
/// La variante debe estar activa y su producto debe ser visible en la tienda
/// (producto, subcategoría y categoría principal activos).
/// Si la variante ya está en el carrito, suma la cantidad.
/// Si el dueño no tiene carrito, lo crea automáticamente: para un usuario, ligado a su Id;
/// para un invitado (sin token o con un token que ya no existe), con un token nuevo
/// generado por el servidor que se devuelve en el resultado.
/// </summary>
public class AddCartItemUseCase
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IProductVariantRepository _variantRepository;

    public AddCartItemUseCase(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IProductVariantRepository variantRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _variantRepository = variantRepository;
    }

    public async Task<AddCartItemResultDto> ExecuteAsync(CartOwner? owner, AddCartItemDto dto)
    {
        var unavailable = $"La variante con Id '{dto.VariantId}' no existe o no está disponible.";

        var variant = await _variantRepository.GetEntityByIdAsync(dto.VariantId);

        if (variant is null || !variant.IsActive)
            throw new InvalidOperationException(unavailable);

        if (!await _productRepository.IsVisibleAsync(variant.ProductId))
            throw new InvalidOperationException(unavailable);

        if (dto.Quantity > variant.Stock)
            throw new InvalidOperationException(
                $"No hay suficiente stock. Stock disponible: {variant.Stock}.");

        var cart = owner is null ? null : await _cartRepository.GetByOwnerAsync(owner);
        Guid? newGuestToken = null;

        if (cart is null)
        {
            cart = owner?.UsuarioId is int usuarioId
                ? ShoppingCart.CreateForUser(usuarioId)
                : ShoppingCart.CreateForGuest();

            newGuestToken = cart.GuestToken;
            await _cartRepository.AddAsync(cart);
            await _cartRepository.SaveChangesAsync();
        }

        var existingItem = await _cartRepository.GetItemByVariantIdAsync(cart.Id, variant.Id);

        if (existingItem is not null)
        {
            var newQuantity = existingItem.Quantity + dto.Quantity;

            if (newQuantity > variant.Stock)
                throw new InvalidOperationException(
                    $"No hay suficiente stock. Stock disponible: {variant.Stock}.");

            existingItem.UpdateQuantity(newQuantity);
        }
        else
        {
            var item = CartItem.Create(cart.Id, variant.ProductId, dto.Quantity, variant.Id);
            await _cartRepository.AddItemAsync(item);
        }

        cart.Touch();
        await _cartRepository.SaveChangesAsync();

        return new AddCartItemResultDto { GuestToken = newGuestToken };
    }
}