using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Domain;

public class ShoppingCartTests
{
    [Fact]
    public void AssignToUser_CarritoInvitado_PasaAlUsuarioYQuitaElToken()
    {
        var cart = TestData.NewGuestCart(1);

        cart.AssignToUser(7);

        Assert.Equal(7, cart.UsuarioId);
        Assert.Null(cart.GuestToken);
        Assert.False(cart.IsGuest);
    }

    [Fact]
    public void AssignToUser_CarritoDeUsuario_LanzaExcepcion()
    {
        var cart = TestData.NewUserCart(1, usuarioId: 7);

        Assert.Throws<InvalidOperationException>(() => cart.AssignToUser(8));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void CreateForUser_UsuarioInvalido_LanzaExcepcion(int usuarioId)
    {
        Assert.Throws<ArgumentException>(() => ShoppingCart.CreateForUser(usuarioId));
    }

    [Fact]
    public void CreateForGuest_GeneraTokenDeInvitado()
    {
        var cart = ShoppingCart.CreateForGuest();

        Assert.True(cart.IsGuest);
        Assert.NotEqual(Guid.Empty, cart.GuestToken);
    }
}
