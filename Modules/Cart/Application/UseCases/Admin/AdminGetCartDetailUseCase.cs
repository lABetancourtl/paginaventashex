using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases.Admin;

/// <summary>
/// Detalle de un carrito para el admin, con el stock y la disponibilidad actual de cada item.
/// </summary>
public class AdminGetCartDetailUseCase
{
    private readonly IAdminCartQueries _queries;

    public AdminGetCartDetailUseCase(IAdminCartQueries queries)
    {
        _queries = queries;
    }

    public async Task<AdminCartDetailDto> ExecuteAsync(int cartId, CancellationToken cancellationToken = default)
    {
        return await _queries.GetCartDetailAsync(cartId, cancellationToken)
               ?? throw new AppException("CART_NOT_FOUND", $"No existe el carrito con Id '{cartId}'.", 404);
    }
}
