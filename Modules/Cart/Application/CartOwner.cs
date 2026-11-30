namespace PaginaVentasNet.Api.Modules.Cart.Application;

/// <summary>
/// Identifica al dueño de un carrito: un usuario autenticado o un invitado con su token.
/// </summary>
public sealed record CartOwner
{
    public int? UsuarioId { get; }
    public Guid? GuestToken { get; }

    public bool IsGuest => GuestToken is not null;

    private CartOwner(int? usuarioId, Guid? guestToken)
    {
        UsuarioId = usuarioId;
        GuestToken = guestToken;
    }

    public static CartOwner ForUser(int usuarioId) => new(usuarioId, null);

    public static CartOwner ForGuest(Guid guestToken) => new(null, guestToken);
}
