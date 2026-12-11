using PaginaVentasNet.Api.Modules.Catalog.Application.Variants.Ports;
using PaginaVentasNet.Api.Modules.Orders.Application.Ports;
using PaginaVentasNet.Api.Modules.Orders.Application.UseCases;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Orders;

public class CancelOrderUseCaseTests
{
    private const int OrderId = 55;
    private const int UsuarioId = 7;

    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IProductVariantRepository _variants = Substitute.For<IProductVariantRepository>();
    private readonly CancelOrderUseCase _useCase;

    public CancelOrderUseCaseTests()
    {
        _useCase = new CancelOrderUseCase(_orders, _variants);
    }

    private Order GivenOrder(OrderStatus status, params OrderItem[] items)
    {
        var order = TestData.NewOrder(OrderId, UsuarioId, status, items);
        _orders.GetEntityByIdAsync(OrderId, Arg.Any<CancellationToken>()).Returns(order);
        return order;
    }

    [Fact]
    public async Task ExecuteAsync_PedidoInexistente_LanzaExcepcion()
    {
        _orders.GetEntityByIdAsync(OrderId, Arg.Any<CancellationToken>()).Returns((Order?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(OrderId, UsuarioId));
    }

    [Fact]
    public async Task ExecuteAsync_PedidoDeOtroUsuario_LanzaExcepcionSinCancelarlo()
    {
        var order = GivenOrder(OrderStatus.PendientePago);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(OrderId, usuarioId: 99));

        Assert.Equal(OrderStatus.PendientePago, order.Status);
        await _orders.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_PedidoSinPagar_DevuelveElStockYNoRequiereDevolucion()
    {
        var variant = TestData.NewVariant(5, stock: 3);
        _variants.GetEntityByIdAsync(5).Returns(variant);
        var order = GivenOrder(OrderStatus.PendientePago, TestData.NewOrderItem(variantId: 5, quantity: 2));

        await _useCase.ExecuteAsync(OrderId, UsuarioId);

        Assert.Equal(OrderStatus.Cancelado, order.Status);
        Assert.Equal(RefundStatus.NotRequired, order.RefundStatus);
        Assert.Equal(5, variant.Stock);
        Assert.Equal(OrderId, variant.Movements.Last().OrderId);
        await _orders.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsAdminAsync_PedidoPagado_QuedaConDevolucionPendiente()
    {
        _variants.GetEntityByIdAsync(5).Returns(TestData.NewVariant(5, stock: 0));
        var order = GivenOrder(OrderStatus.Confirmado, TestData.NewOrderItem(variantId: 5, quantity: 1));

        await _useCase.ExecuteAsAdminAsync(OrderId);

        Assert.Equal(RefundStatus.Pending, order.RefundStatus);
    }

    [Fact]
    public async Task ExecuteAsync_ItemSinVariante_SeOmiteYElRestoSeDevuelve()
    {
        var variant = TestData.NewVariant(5, stock: 0);
        _variants.GetEntityByIdAsync(5).Returns(variant);
        GivenOrder(OrderStatus.PendientePago,
            TestData.NewOrderItem(variantId: null, quantity: 4),
            TestData.NewOrderItem(variantId: 5, quantity: 1));

        await _useCase.ExecuteAsync(OrderId, UsuarioId);

        Assert.Equal(1, variant.Stock);
        await _variants.Received(1).GetEntityByIdAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task ExecuteAsync_PedidoEnviado_LanzaExcepcionSinTocarElStock()
    {
        var variant = TestData.NewVariant(5, stock: 3);
        _variants.GetEntityByIdAsync(5).Returns(variant);
        GivenOrder(OrderStatus.Enviado, TestData.NewOrderItem(variantId: 5, quantity: 2));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(OrderId, UsuarioId));

        Assert.Equal(3, variant.Stock);
        await _orders.DidNotReceive().SaveChangesAsync();
    }
}
