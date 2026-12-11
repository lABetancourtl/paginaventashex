using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Domain;

public class ProductVariantTests
{
    [Fact]
    public void Create_ConStock_RegistraMovimientoDeStockInicial()
    {
        var variant = ProductVariant.Create(1, null, null, " sku-1 ", 10);

        var movement = Assert.Single(variant.Movements);
        Assert.Equal(StockMovementType.InitialStock, movement.Type);
        Assert.Equal(10, variant.Stock);
        Assert.Equal("SKU-1", variant.Sku);
    }

    [Fact]
    public void Create_SinStock_NoRegistraMovimientos()
    {
        var variant = ProductVariant.Create(1, null, null, "SKU-1", 0);

        Assert.Empty(variant.Movements);
    }

    [Fact]
    public void ReduceStock_Venta_DescuentaYLigaElMovimientoAlPedido()
    {
        var variant = TestData.NewVariant(5, stock: 10);

        variant.ReduceStock(3, orderId: 99);

        Assert.Equal(7, variant.Stock);
        var movement = variant.Movements.Last();
        Assert.Equal(StockMovementType.Sale, movement.Type);
        Assert.Equal(-3, movement.Quantity);
        Assert.Equal(7, movement.StockAfter);
        Assert.Equal(99, movement.OrderId);
    }

    [Fact]
    public void ReduceStock_MasQueElStock_LanzaExcepcionSinTocarElStock()
    {
        var variant = TestData.NewVariant(5, stock: 2);

        Assert.Throws<InvalidOperationException>(() => variant.ReduceStock(3, orderId: 99));
        Assert.Equal(2, variant.Stock);
    }

    [Fact]
    public void RestoreStock_Cancelacion_SumaElStock()
    {
        var variant = TestData.NewVariant(5, stock: 1);

        variant.RestoreStock(4, orderId: 99);

        Assert.Equal(5, variant.Stock);
        Assert.Equal(StockMovementType.OrderCancellation, variant.Movements.Last().Type);
    }

    [Theory]
    [InlineData(StockMovementType.Damage)]
    [InlineData(StockMovementType.Loss)]
    public void RegisterMovement_Bajas_RestanStock(StockMovementType type)
    {
        var variant = TestData.NewVariant(5, stock: 10);

        variant.RegisterMovement(type, 4, "Prenda dañada");

        Assert.Equal(6, variant.Stock);
    }

    [Theory]
    [InlineData(StockMovementType.Restock)]
    [InlineData(StockMovementType.CustomerReturn)]
    public void RegisterMovement_Entradas_SumanStock(StockMovementType type)
    {
        var variant = TestData.NewVariant(5, stock: 10);

        variant.RegisterMovement(type, 4);

        Assert.Equal(14, variant.Stock);
    }

    [Fact]
    public void RegisterMovement_BajaMayorQueElStock_LanzaExcepcion()
    {
        var variant = TestData.NewVariant(5, stock: 2);

        Assert.Throws<ArgumentException>(() => variant.RegisterMovement(StockMovementType.Loss, 3, "Robo"));
        Assert.Equal(2, variant.Stock);
    }

    [Fact]
    public void RegisterMovement_Ajuste_LanzaExcepcion()
    {
        var variant = TestData.NewVariant(5, stock: 10);

        Assert.Throws<ArgumentException>(() => variant.RegisterMovement(StockMovementType.Adjustment, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void RegisterMovement_CantidadNoPositiva_LanzaExcepcion(int quantity)
    {
        var variant = TestData.NewVariant(5, stock: 10);

        Assert.Throws<ArgumentException>(() => variant.RegisterMovement(StockMovementType.Restock, quantity));
    }

    [Fact]
    public void AdjustStockTo_StockReal_RegistraLaDiferencia()
    {
        var variant = TestData.NewVariant(5, stock: 10);

        var movement = variant.AdjustStockTo(7, "Conteo físico", usuarioId: 3);

        Assert.Equal(7, variant.Stock);
        Assert.Equal(StockMovementType.Adjustment, movement.Type);
        Assert.Equal(-3, movement.Quantity);
        Assert.Equal(3, movement.CreatedByUsuarioId);
    }

    [Theory]
    [InlineData(10)] // el mismo stock: nada que ajustar
    [InlineData(-1)]
    public void AdjustStockTo_IgualONegativo_LanzaExcepcion(int realStock)
    {
        var variant = TestData.NewVariant(5, stock: 10);

        Assert.Throws<ArgumentException>(() => variant.AdjustStockTo(realStock, "Conteo", usuarioId: 3));
    }
}
