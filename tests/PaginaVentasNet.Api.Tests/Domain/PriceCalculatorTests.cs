using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Tests.TestSupport;

namespace PaginaVentasNet.Api.Tests.Domain;

public class PriceCalculatorTests
{
    [Theory]
    [InlineData(100_000, null, 100_000)]   // sin descuento: el mismo precio
    [InlineData(100_000, 10, 90_000)]
    [InlineData(99_900, 15, 84_915)]
    [InlineData(49_990, 33, 33_493)]        // 33_493.3 se redondea a pesos enteros
    [InlineData(15, 10, 14)]                // 13.5: el medio se redondea alejándose de cero
    [InlineData(25, 10, 23)]                // 22.5 -> 23 (no al par, como haría el redondeo bancario)
    public void Final_DevuelvePrecioConDescuentoEnPesosEnteros(decimal price, int? discountPercent, decimal expected)
    {
        var result = PriceCalculator.Final(price, discountPercent);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ProductFinalPrice_UsaLaMismaRegla()
    {
        var product = TestData.NewProduct(id: 1, price: 25m, discountPercent: 10);

        Assert.Equal(PriceCalculator.Final(25m, 10), product.FinalPrice);
    }
}
