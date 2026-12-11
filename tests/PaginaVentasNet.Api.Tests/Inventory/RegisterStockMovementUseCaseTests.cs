using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Inventory.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Inventory;

public class RegisterStockMovementUseCaseTests
{
    private const int UsuarioId = 3;

    private readonly IInventoryRepository _inventory = Substitute.For<IInventoryRepository>();
    private readonly RegisterStockMovementUseCase _useCase;

    public RegisterStockMovementUseCaseTests()
    {
        _useCase = new RegisterStockMovementUseCase(_inventory);
    }

    private void GivenVariants(params ProductVariant[] variants)
        => _inventory.GetVariantsByIdsAsync(Arg.Any<IEnumerable<int>>()).Returns(variants.ToList());

    private static RegisterStockMovementDto Dto(StockMovementType type, string? note, params (int VariantId, int Quantity)[] items)
        => new()
        {
            Type = type,
            Note = note,
            Items = items.Select(i => new StockMovementItemDto { VariantId = i.VariantId, Quantity = i.Quantity }).ToList()
        };

    [Theory]
    [InlineData(StockMovementType.InitialStock)]
    [InlineData(StockMovementType.Sale)]
    [InlineData(StockMovementType.OrderCancellation)]
    [InlineData(StockMovementType.Adjustment)]
    public async Task ExecuteAsync_TipoNoManual_Lanza400(StockMovementType type)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _useCase.ExecuteAsync(Dto(type, "nota", (5, 1)), UsuarioId));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("INVENTORY_VALIDATION", ex.Code);
    }

    [Theory]
    [InlineData(StockMovementType.Damage, null)]
    [InlineData(StockMovementType.Loss, "   ")]
    public async Task ExecuteAsync_BajaSinMotivo_Lanza400(StockMovementType type, string? note)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _useCase.ExecuteAsync(Dto(type, note, (5, 1)), UsuarioId));

        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task ExecuteAsync_VarianteRepetida_Lanza400()
    {
        var dto = Dto(StockMovementType.Restock, null, (5, 1), (5, 2));

        var ex = await Assert.ThrowsAsync<AppException>(() => _useCase.ExecuteAsync(dto, UsuarioId));

        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task ExecuteAsync_VarianteInexistente_Lanza404()
    {
        GivenVariants(TestData.NewVariant(5));

        var ex = await Assert.ThrowsAsync<AppException>(
            () => _useCase.ExecuteAsync(Dto(StockMovementType.Restock, null, (5, 1), (6, 1)), UsuarioId));

        Assert.Equal(404, ex.StatusCode);
        Assert.Equal("VARIANT_NOT_FOUND", ex.Code);
        await _inventory.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_BajaMayorQueElStock_Lanza400ConElSkuYNoGuarda()
    {
        GivenVariants(TestData.NewVariant(5, stock: 2, sku: "CAM-M"));

        var ex = await Assert.ThrowsAsync<AppException>(
            () => _useCase.ExecuteAsync(Dto(StockMovementType.Damage, "Rota", (5, 3)), UsuarioId));

        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("CAM-M", ex.Message);
        await _inventory.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExecuteAsync_ReposicionDeVariasVariantes_ActualizaStockYGuardaUnaVez()
    {
        var first = TestData.NewVariant(5, stock: 2);
        var second = TestData.NewVariant(6, stock: 0, sku: "SKU-2");
        GivenVariants(first, second);

        var count = await _useCase.ExecuteAsync(Dto(StockMovementType.Restock, null, (5, 3), (6, 10)), UsuarioId);

        Assert.Equal(2, count);
        Assert.Equal(5, first.Stock);
        Assert.Equal(10, second.Stock);
        Assert.Equal(UsuarioId, first.Movements.Last().CreatedByUsuarioId);
        await _inventory.Received(1).SaveChangesAsync();
    }
}
