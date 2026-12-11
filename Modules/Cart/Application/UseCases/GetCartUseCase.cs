using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases;

/// <summary>
/// Caso de uso para obtener el carrito de un usuario o de un invitado.
/// Si no tiene carrito, retorna uno vacío.
/// </summary>
public class GetCartUseCase
{
    private readonly ICartRepository _repository;

    public GetCartUseCase(ICartRepository repository)
    {
        _repository = repository;
    }

    public async Task<CartResponseDto> ExecuteAsync(CartOwner? owner, CancellationToken cancellationToken = default)
    {
        if (owner is null)
            return new CartResponseDto();

        var cart = await _repository.GetCartDtoByOwnerAsync(owner, cancellationToken);

        return cart ?? new CartResponseDto();
    }
}
