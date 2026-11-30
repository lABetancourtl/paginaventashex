using PaginaVentasNet.Api.Modules.Cart.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases;

/// <summary>
/// Caso de uso para vaciar el carrito completo del usuario o del invitado.
/// </summary>
public class ClearCartUseCase
{
    private readonly ICartRepository _cartRepository;

    public ClearCartUseCase(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task ExecuteAsync(CartOwner owner)
    {
        var cart = await _cartRepository.GetByOwnerAsync(owner);

        if (cart is null)
            throw new InvalidOperationException("No tienes un carrito activo.");

        await _cartRepository.ClearItemsAsync(cart.Id);
        cart.Touch();
        await _cartRepository.SaveChangesAsync();
    }
}