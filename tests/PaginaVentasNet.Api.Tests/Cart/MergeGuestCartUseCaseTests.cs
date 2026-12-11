using PaginaVentasNet.Api.Modules.Cart.Application;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Application.UseCases;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Cart;

public class MergeGuestCartUseCaseTests
{
    private const int UsuarioId = 7;
    private const int VariantId = 5;
    private const int ProductId = 1;

    private readonly Guid _guestToken;
    private readonly ShoppingCart _userCart = TestData.NewUserCart(30, UsuarioId);
    private readonly ICartRepository _carts = Substitute.For<ICartRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IProductVariantRepository _variants = Substitute.For<IProductVariantRepository>();
    private readonly MergeGuestCartUseCase _useCase;

    public MergeGuestCartUseCaseTests()
    {
        _useCase = new MergeGuestCartUseCase(_carts, _products, _variants);
        _products.IsVisibleAsync(ProductId).Returns(true);
        _guestToken = Guid.NewGuid();
    }

    /// <summary>Carrito invitado con un item de la variante 5 y el stock indicado para esa variante.</summary>
    private ShoppingCart GivenGuestCart(int guestQuantity, int stock, bool active = true)
    {
        var guestCart = TestData.NewGuestCart(40, TestData.NewCartItem(1, 40, VariantId, guestQuantity))
            .With("GuestToken", (Guid?)_guestToken);
        _carts.GetByOwnerAsync(CartOwner.ForGuest(_guestToken)).Returns(guestCart);
        _carts.GetByOwnerAsync(CartOwner.ForUser(UsuarioId)).Returns(_userCart);
        _variants.GetByIdsWithAttributesAsync(Arg.Any<IEnumerable<int>>())
            .Returns(new List<ProductVariant> { TestData.NewVariant(VariantId, ProductId, stock, active) });
        return guestCart;
    }

    [Fact]
    public async Task ExecuteAsync_SinCarritoInvitado_NoGuardaNada()
    {
        _carts.GetByOwnerAsync(CartOwner.ForGuest(_guestToken)).Returns((ShoppingCart?)null);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_UsuarioSinCarrito_ElCarritoInvitadoPasaAlUsuario()
    {
        var guestCart = GivenGuestCart(guestQuantity: 2, stock: 10);
        _carts.GetByOwnerAsync(CartOwner.ForUser(UsuarioId)).Returns((ShoppingCart?)null);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        Assert.Equal(UsuarioId, guestCart.UsuarioId);
        Assert.False(guestCart.IsGuest);
        await _carts.DidNotReceive().RemoveAsync(Arg.Any<ShoppingCart>());
        await _carts.Received(1).SaveChangesAsync();
    }

    [Theory]
    [InlineData(8, 5, 5)]      // limitado al stock
    [InlineData(150, 500, 100)] // limitado al máximo por item
    [InlineData(3, 10, 3)]
    public async Task ExecuteAsync_ItemNuevo_SeAgregaLimitadoAlStockYAlMaximo(int guestQuantity, int stock, int expected)
    {
        GivenGuestCart(guestQuantity, stock);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.Received(1).AddItemAsync(
            Arg.Is<CartItem>(i => i.CartId == _userCart.Id && i.VariantId == VariantId && i.Quantity == expected));
    }

    [Fact]
    public async Task ExecuteAsync_ItemExistente_SumaLasCantidadesHastaElStock()
    {
        GivenGuestCart(guestQuantity: 3, stock: 4);
        var existing = TestData.NewCartItem(2, _userCart.Id, VariantId, quantity: 2);
        _userCart.Items.Add(existing);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        Assert.Equal(4, existing.Quantity);
        await _carts.DidNotReceive().AddItemAsync(Arg.Any<CartItem>());
    }

    [Fact]
    public async Task ExecuteAsync_ItemExistente_NuncaReduceLoQueElUsuarioYaTenia()
    {
        GivenGuestCart(guestQuantity: 1, stock: 3);
        var existing = TestData.NewCartItem(2, _userCart.Id, VariantId, quantity: 6);
        _userCart.Items.Add(existing);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        Assert.Equal(6, existing.Quantity);
    }

    [Fact]
    public async Task ExecuteAsync_VarianteInactiva_NoSeAgrega()
    {
        GivenGuestCart(guestQuantity: 2, stock: 10, active: false);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.DidNotReceive().AddItemAsync(Arg.Any<CartItem>());
    }

    [Fact]
    public async Task ExecuteAsync_ProductoNoVisible_NoSeAgrega()
    {
        GivenGuestCart(guestQuantity: 2, stock: 10);
        _products.IsVisibleAsync(ProductId).Returns(false);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.DidNotReceive().AddItemAsync(Arg.Any<CartItem>());
    }

    [Fact]
    public async Task ExecuteAsync_VarianteSinStock_NoSeAgrega()
    {
        GivenGuestCart(guestQuantity: 2, stock: 0);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.DidNotReceive().AddItemAsync(Arg.Any<CartItem>());
    }

    [Fact]
    public async Task ExecuteAsync_ConCarritoDeUsuario_BorraElCarritoInvitadoYGuarda()
    {
        var guestCart = GivenGuestCart(guestQuantity: 2, stock: 10);

        await _useCase.ExecuteAsync(UsuarioId, _guestToken);

        await _carts.Received(1).RemoveAsync(guestCart);
        await _carts.Received(1).SaveChangesAsync();
    }
}
