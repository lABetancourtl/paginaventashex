namespace PaginaVentasNet.Api.Modules.Cart.Application.Dtos;

/// <summary>
/// Resultado de agregar un item al carrito.
/// GuestToken solo viene cuando se acaba de crear un carrito de invitado:
/// el frontend debe guardarlo y enviarlo en el header X-Cart-Token.
/// </summary>
public class AddCartItemResultDto
{
    public Guid? GuestToken { get; set; }
}
