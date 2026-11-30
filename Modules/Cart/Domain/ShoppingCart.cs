namespace PaginaVentasNet.Api.Modules.Cart.Domain;

/// <summary>
/// Representa un carrito de compras.
/// Pertenece a un usuario registrado (UsuarioId) o a un invitado (GuestToken), nunca a ambos.
/// Cada usuario y cada token de invitado tienen un solo carrito.
/// </summary>
public class ShoppingCart
{
    public int Id { get; private set; }
    public int? UsuarioId { get; private set; }
    public Guid? GuestToken { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    public bool IsGuest => GuestToken is not null;

    private ShoppingCart() { }

    public static ShoppingCart CreateForUser(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("El usuario es obligatorio.");

        var now = DateTime.UtcNow;
        return new ShoppingCart
        {
            UsuarioId = usuarioId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    /// <summary>
    /// Crea un carrito de invitado con un token generado por el servidor.
    /// </summary>
    public static ShoppingCart CreateForGuest()
    {
        var now = DateTime.UtcNow;
        return new ShoppingCart
        {
            GuestToken = Guid.NewGuid(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    /// <summary>
    /// Convierte un carrito de invitado en el carrito de un usuario (al iniciar sesión).
    /// </summary>
    public void AssignToUser(int usuarioId)
    {
        if (!IsGuest)
            throw new InvalidOperationException("Solo un carrito de invitado puede asignarse a un usuario.");

        if (usuarioId <= 0)
            throw new ArgumentException("El usuario es obligatorio.");

        UsuarioId = usuarioId;
        GuestToken = null;
        Touch();
    }

    /// <summary>
    /// Marca el carrito como modificado. Se usa para expirar carritos de invitado abandonados.
    /// </summary>
    public void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
