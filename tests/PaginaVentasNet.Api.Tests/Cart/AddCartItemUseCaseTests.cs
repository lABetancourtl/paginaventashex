using PaginaVentasNet.Api.Modules.Cart.Application;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Application.UseCases;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Cart;

public class AddCartItemUseCaseTests
{
    private const int VariantId = 5;
    private const int ProductId = 1;

    private readonly ICartRepository _carts = Substitute.For<ICartRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IProductVariantRepository _variants = Substitute.For<IProductVariantRepository>();
    private readonly AddCartItemUseCase _useCase;

    public AddCartItemUseCaseTests()
    {
        _useCase = new AddCartItemUseCase(_carts, _products, _variants);
        _products.IsVisibleAsync(ProductId).Returns(true);
        _carts.GetItemByVariantIdAsync(Arg.Any<int>(), Arg.Any<int>()).Returns((CartItem?)null);
    }

    private void GivenVariant(int stock = 10, bool active = true)
        => _variants.GetEntityByIdAsync(VariantId)
            .Returns(TestData.NewVariant(VariantId, ProductId, stock, active));

    private static AddCartItemDto Dto(int quantity) => new() { VariantId = VariantId, Quantity = quantity };

    [Fact]
    public async Task ExecuteAsync_VarianteInexistente_LanzaExcepcion()
    {
        _variants.GetEntityByIdAsync(VariantId).Returns((Modules.Catalog.Domain.ProductVariant?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(null, Dto(1)));
    }

    [Fact]
    public async Task ExecuteAsync_VarianteInactiva_LanzaExcepcion()
    {
        GivenVariant(active: false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(null, Dto(1)));
    }

    [Fact]
    public async Task ExecuteAsync_ProductoNoVisible_LanzaExcepcion()
    {
        GivenVariant();
        _products.IsVisibleAsync(ProductId).Returns(false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(null, Dto(1)));
    }

    [Fact]
    public async Task ExecuteAsync_CantidadMayorQueElStock_LanzaExcepcionSinGuardar()
    {
        GivenVariant(stock: 2);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(null, Dto(3)));

        Assert.Contains("Stock disponible: 2", ex.Message);
        await _carts.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_InvitadoSinCarrito_CreaCarritoDeInvitadoYDevuelveSuToken()
    {
        GivenVariant();
        ShoppingCart? created = null;
        await _carts.AddAsync(Arg.Do<ShoppingCart>(c => created = c));

        var result = await _useCase.ExecuteAsync(null, Dto(2));

        Assert.NotNull(created);
        Assert.True(created.IsGuest);
        Assert.Equal(created.GuestToken, result.GuestToken);
        await _carts.Received(1).AddItemAsync(Arg.Is<CartItem>(i => i.VariantId == VariantId && i.Quantity == 2));
    }

    [Fact]
    public async Task ExecuteAsync_UsuarioSinCarrito_CreaCarritoDelUsuarioSinToken()
    {
        GivenVariant();
        var owner = CartOwner.ForUser(7);
        _carts.GetByOwnerAsync(owner).Returns((ShoppingCart?)null);
        ShoppingCart? created = null;
        await _carts.AddAsync(Arg.Do<ShoppingCart>(c => created = c));

        var result = await _useCase.ExecuteAsync(owner, Dto(1));

        Assert.Equal(7, created?.UsuarioId);
        Assert.Null(result.GuestToken);
    }

    [Fact]
    public async Task ExecuteAsync_CarritoExistente_NoCreaOtroYAgregaElItem()
    {
        GivenVariant();
        var owner = CartOwner.ForUser(7);
        _carts.GetByOwnerAsync(owner).Returns(TestData.NewUserCart(30, usuarioId: 7));

        var result = await _useCase.ExecuteAsync(owner, Dto(1));

        await _carts.DidNotReceive().AddAsync(Arg.Any<ShoppingCart>());
        await _carts.Received(1).AddItemAsync(Arg.Is<CartItem>(i => i.CartId == 30));
        Assert.Null(result.GuestToken);
    }

    [Fact]
    public async Task ExecuteAsync_ItemYaEnElCarrito_SumaLasCantidades()
    {
        GivenVariant(stock: 10);
        var owner = CartOwner.ForUser(7);
        var existing = TestData.NewCartItem(1, cartId: 30, VariantId, quantity: 3);
        _carts.GetByOwnerAsync(owner).Returns(TestData.NewUserCart(30, 7, existing));
        _carts.GetItemByVariantIdAsync(30, VariantId).Returns(existing);

        await _useCase.ExecuteAsync(owner, Dto(2));

        Assert.Equal(5, existing.Quantity);
        await _carts.DidNotReceive().AddItemAsync(Arg.Any<CartItem>());
        await _carts.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_SumaSuperaElStock_LanzaExcepcionSinCambiarLaCantidad()
    {
        GivenVariant(stock: 10);
        var owner = CartOwner.ForUser(7);
        var existing = TestData.NewCartItem(1, cartId: 30, VariantId, quantity: 3);
        _carts.GetByOwnerAsync(owner).Returns(TestData.NewUserCart(30, 7, existing));
        _carts.GetItemByVariantIdAsync(30, VariantId).Returns(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(owner, Dto(8)));

        Assert.Equal(3, existing.Quantity);
    }
}
