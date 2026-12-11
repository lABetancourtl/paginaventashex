using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Modules.Identity.Application.Addresses.Ports;
using PaginaVentasNet.Api.Modules.Identity.Domain;
using PaginaVentasNet.Api.Modules.Orders.Application.Dtos;
using PaginaVentasNet.Api.Modules.Orders.Application.Ports;
using PaginaVentasNet.Api.Modules.Orders.Application.UseCases;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Orders;

public class CreateOrderUseCaseTests
{
    private const int UsuarioId = 7;
    private const int DireccionId = 3;
    private const int CartId = 30;
    private const int NewOrderId = 55;

    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly ICartRepository _carts = Substitute.For<ICartRepository>();
    private readonly IDireccionRepository _direcciones = Substitute.For<IDireccionRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IProductVariantRepository _variants = Substitute.For<IProductVariantRepository>();
    private readonly CreateOrderUseCase _useCase;
    private Order? _savedOrder;

    public CreateOrderUseCaseTests()
    {
        _useCase = new CreateOrderUseCase(_orders, _carts, _direcciones, _products, _variants);

        _direcciones.GetEntityByIdAsync(DireccionId).Returns(
            Direccion.Create(UsuarioId, 5, 5001, "Calle 1 # 2-3", "Ana").WithId(DireccionId));
        _direcciones.GetDepartamentoNombreAsync(Arg.Any<int>()).Returns("Antioquia");
        _direcciones.GetMunicipioNombreAsync(Arg.Any<int>()).Returns("Medellín");

        // La transacción ejecuta el trabajo que recibe
        _orders.ExecuteInTransactionAsync(Arg.Any<Func<Task>>()).Returns(ci => ci.Arg<Func<Task>>()());

        // El primer guardado simula que la base de datos asigna el Id del pedido
        _orders.AddAsync(Arg.Do<Order>(o => _savedOrder = o));
        _orders.SaveChangesAsync().Returns(_ =>
        {
            _savedOrder?.WithId(NewOrderId);
            return Task.CompletedTask;
        });
    }

    private static CreateOrderDto Dto => new() { DireccionId = DireccionId };

    /// <summary>Carrito del usuario con los items dados; registra sus variantes y productos visibles.</summary>
    private void GivenCart(params (CartItem Item, ProductVariant Variant, Product Product)[] lines)
    {
        _carts.GetByUsuarioIdAsync(UsuarioId)
            .Returns(TestData.NewUserCart(CartId, UsuarioId, lines.Select(l => l.Item).ToArray()));
        _variants.GetByIdsWithAttributesAsync(Arg.Any<IEnumerable<int>>())
            .Returns(lines.Select(l => l.Variant).ToList());

        foreach (var (_, _, product) in lines)
        {
            _products.GetEntityByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
            _products.IsVisibleAsync(product.Id).Returns(true);
        }
    }

    [Fact]
    public async Task ExecuteAsync_SinCarrito_LanzaExcepcion()
    {
        _carts.GetByUsuarioIdAsync(UsuarioId).Returns((ShoppingCart?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));
    }

    [Fact]
    public async Task ExecuteAsync_CarritoVacio_LanzaExcepcion()
    {
        _carts.GetByUsuarioIdAsync(UsuarioId).Returns(TestData.NewUserCart(CartId, UsuarioId));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));
    }

    [Fact]
    public async Task ExecuteAsync_DireccionDeOtroUsuario_LanzaExcepcion()
    {
        var product = TestData.NewProduct(10);
        GivenCart((TestData.NewCartItem(1, CartId, 5, 1, product.Id), TestData.NewVariant(5, product.Id), product));
        _direcciones.GetEntityByIdAsync(DireccionId).Returns(
            Direccion.Create(usuarioId: 99, 5, 5001, "Calle 1", "Otro").WithId(DireccionId));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));
    }

    [Fact]
    public async Task ExecuteAsync_VarianteYaNoExiste_LanzaExcepcion()
    {
        var product = TestData.NewProduct(10);
        GivenCart((TestData.NewCartItem(1, CartId, 5, 1, product.Id), TestData.NewVariant(5, product.Id), product));
        _variants.GetByIdsWithAttributesAsync(Arg.Any<IEnumerable<int>>()).Returns(new List<ProductVariant>());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));
    }

    [Fact]
    public async Task ExecuteAsync_VarianteInactiva_LanzaExcepcion()
    {
        var product = TestData.NewProduct(10);
        GivenCart((TestData.NewCartItem(1, CartId, 5, 1, product.Id), TestData.NewVariant(5, product.Id, active: false), product));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));
    }

    [Fact]
    public async Task ExecuteAsync_StockInsuficiente_ElMensajeNombraTallaYColorYNoGuarda()
    {
        var product = TestData.NewProduct(10, name: "Camiseta");
        var variant = TestData.NewVariantWithAttributes(5, product.Id, stock: 1, sizeName: "M", colorName: "Negro");
        GivenCart((TestData.NewCartItem(1, CartId, 5, quantity: 2, product.Id), variant, product));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(UsuarioId, Dto));

        Assert.Contains("Camiseta (M, Negro)", ex.Message);
        Assert.Contains("Stock disponible: 1", ex.Message);
        await _orders.DidNotReceive().ExecuteInTransactionAsync(Arg.Any<Func<Task>>());
    }

    [Fact]
    public async Task ExecuteAsync_PedidoValido_CalculaElTotalConElPrecioConDescuento()
    {
        var discounted = TestData.NewProduct(10, price: 100_000m, discountPercent: 10); // 90.000 c/u
        var regular = TestData.NewProduct(11, price: 50_000m);
        GivenCart(
            (TestData.NewCartItem(1, CartId, 5, quantity: 2, discounted.Id), TestData.NewVariant(5, discounted.Id), discounted),
            (TestData.NewCartItem(2, CartId, 6, quantity: 1, regular.Id), TestData.NewVariant(6, regular.Id, sku: "SKU-2"), regular));

        await _useCase.ExecuteAsync(UsuarioId, Dto);

        Assert.NotNull(_savedOrder);
        Assert.Equal(230_000m, _savedOrder.Total); // 2 x 90.000 + 50.000
        Assert.Equal(OrderStatus.PendientePago, _savedOrder.Status);
    }

    [Fact]
    public async Task ExecuteAsync_PedidoValido_GuardaUnaFotoDelPrecioDeCadaItem()
    {
        var product = TestData.NewProduct(10, price: 100_000m, discountPercent: 10);
        GivenCart((TestData.NewCartItem(1, CartId, 5, quantity: 2, product.Id), TestData.NewVariant(5, product.Id, sku: "CAM-M"), product));

        await _useCase.ExecuteAsync(UsuarioId, Dto);

        var item = Assert.Single(_savedOrder!.Items);
        Assert.Equal(100_000m, item.BasePrice);
        Assert.Equal(10, item.DiscountPercent);
        Assert.Equal(90_000m, item.ProductPrice);
        Assert.Equal(180_000m, item.Subtotal);
        Assert.Equal("CAM-M", item.Sku);
        Assert.Equal(5, item.VariantId);
    }

    [Fact]
    public async Task ExecuteAsync_PedidoValido_DescuentaStockVaciaCarritoYDevuelveElId()
    {
        var product = TestData.NewProduct(10);
        var variant = TestData.NewVariant(5, product.Id, stock: 10);
        GivenCart((TestData.NewCartItem(1, CartId, 5, quantity: 3, product.Id), variant, product));

        var orderId = await _useCase.ExecuteAsync(UsuarioId, Dto);

        Assert.Equal(NewOrderId, orderId);
        Assert.Equal(7, variant.Stock);
        var sale = variant.Movements.Last();
        Assert.Equal(StockMovementType.Sale, sale.Type);
        Assert.Equal(NewOrderId, sale.OrderId); // el movimiento queda ligado al pedido ya guardado
        await _carts.Received(1).ClearItemsAsync(CartId);
        await _orders.Received(2).SaveChangesAsync();
    }
}
