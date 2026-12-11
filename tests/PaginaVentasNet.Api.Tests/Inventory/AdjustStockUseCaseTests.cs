using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Inventory;

public class AdjustStockUseCaseTests
{
    private readonly IInventoryRepository _inventory = Substitute.For<IInventoryRepository>();
    private readonly AdjustStockUseCase _useCase;

    public AdjustStockUseCaseTests()
    {
        _useCase = new AdjustStockUseCase(_inventory);
    }

    private static AdjustStockDto Dto(int realStock) => new() { VariantId = 5, RealStock = realStock, Note = "Conteo físico" };

    [Fact]
    public async Task ExecuteAsync_VarianteInexistente_Lanza404()
    {
        _inventory.GetVariantByIdAsync(5).Returns((ProductVariant?)null);

        var ex = await Assert.ThrowsAsync<AppException>(() => _useCase.ExecuteAsync(Dto(3), usuarioId: 1));

        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task ExecuteAsync_MismoStock_Lanza400SinGuardar()
    {
        _inventory.GetVariantByIdAsync(5).Returns(TestData.NewVariant(5, stock: 4));

        var ex = await Assert.ThrowsAsync<AppException>(() => _useCase.ExecuteAsync(Dto(4), usuarioId: 1));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("INVENTORY_VALIDATION", ex.Code);
        await _inventory.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_StockReal_AjustaGuardaYDevuelveElNuevoStock()
    {
        var variant = TestData.NewVariant(5, stock: 4);
        _inventory.GetVariantByIdAsync(5).Returns(variant);

        var result = await _useCase.ExecuteAsync(Dto(9), usuarioId: 1);

        Assert.Equal(9, result);
        Assert.Equal(StockMovementType.Adjustment, variant.Movements.Last().Type);
        await _inventory.Received(1).SaveChangesAsync();
    }
}
