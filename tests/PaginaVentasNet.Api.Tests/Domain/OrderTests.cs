using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void Cancel_PedidoSinPagar_NoRequiereDevolucion()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.PendientePago);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelado, order.Status);
        Assert.Equal(RefundStatus.NotRequired, order.RefundStatus);
    }

    [Fact]
    public void Cancel_PedidoConfirmado_DejaDevolucionPendiente()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Confirmado);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelado, order.Status);
        Assert.Equal(RefundStatus.Pending, order.RefundStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Enviado)]
    [InlineData(OrderStatus.Cancelado)]
    public void Cancel_PedidoEnviadoOCancelado_LanzaExcepcion(OrderStatus status)
    {
        var order = TestData.NewOrder(1, usuarioId: 7, status);

        Assert.Throws<InvalidOperationException>(order.Cancel);
    }

    [Fact]
    public void MarkRefunded_ConDevolucionPendiente_LaCompleta()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Confirmado);
        order.Cancel();

        order.MarkRefunded();

        Assert.Equal(RefundStatus.Completed, order.RefundStatus);
        Assert.NotNull(order.RefundedAtUtc);
    }

    [Fact]
    public void MarkRefunded_SinDevolucionPendiente_LanzaExcepcion()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Cancelado); // cancelado sin pagar

        Assert.Throws<InvalidOperationException>(order.MarkRefunded);
    }

    [Fact]
    public void UpdateStatus_DeConfirmadoAEnviado_CambiaElEstado()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Confirmado);

        order.UpdateStatus(OrderStatus.Enviado);

        Assert.Equal(OrderStatus.Enviado, order.Status);
    }

    [Theory]
    [InlineData(OrderStatus.PendientePago)]
    [InlineData(OrderStatus.Enviado)]
    [InlineData(OrderStatus.Cancelado)]
    public void UpdateStatus_DesdeEstadoNoConfirmado_LanzaExcepcion(OrderStatus current)
    {
        var order = TestData.NewOrder(1, usuarioId: 7, current);

        Assert.Throws<InvalidOperationException>(() => order.UpdateStatus(OrderStatus.Enviado));
    }

    [Fact]
    public void UpdateStatus_DeConfirmadoACancelado_LanzaExcepcion()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Confirmado);

        Assert.Throws<InvalidOperationException>(() => order.UpdateStatus(OrderStatus.Cancelado));
    }

    [Fact]
    public void ConfirmPayment_PedidoYaConfirmado_LanzaExcepcion()
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.Confirmado);

        Assert.Throws<InvalidOperationException>(order.ConfirmPayment);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetTotal_CeroONegativo_LanzaExcepcion(decimal total)
    {
        var order = TestData.NewOrder(1, usuarioId: 7, OrderStatus.PendientePago);

        Assert.Throws<ArgumentException>(() => order.SetTotal(total));
    }
}
