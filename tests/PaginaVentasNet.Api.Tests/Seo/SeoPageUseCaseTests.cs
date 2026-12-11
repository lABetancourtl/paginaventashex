using System.Text.Json;
using System.Text.RegularExpressions;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Categories.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Application.Media.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.UseCases;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Modules.Seo.Application;
using PaginaVentasNet.Api.Modules.Seo.Application.Ports;
using PaginaVentasNet.Api.Modules.Seo.Application.UseCases;

namespace PaginaVentasNet.Api.Tests.Seo;

public class SeoPageUseCaseTests
{
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly ICategoryRepository _categories = Substitute.For<ICategoryRepository>();
    private readonly IHtmlShellProvider _shell = Substitute.For<IHtmlShellProvider>();
    private readonly SeoOptions _options = new() { SiteUrl = "https://tisoro.com" };

    public SeoPageUseCaseTests()
    {
        _shell.GetAsync(Arg.Any<CancellationToken>()).Returns(SeoHtmlRendererTests.Shell);
        _categories.GetTreeAsync(false, Arg.Any<CancellationToken>()).Returns(new List<CategoryTreeDto>
        {
            new()
            {
                Id = 1, Name = "Niña", Slug = "nina", IsActive = true,
                Children = { new CategoryTreeDto { Id = 2, Name = "Bodys", Slug = "bodys-nina", ParentCategoryId = 1, IsActive = true } },
            },
        });
    }

    private GetProductSeoPageUseCase ProductUseCase() =>
        new(new GetProductByIdUseCase(_products), _shell, _options);

    private GetCategorySeoPageUseCase CategoryUseCase() =>
        new(new GetCategoryTreeUseCase(_categories), _shell, _options);

    private static ProductResponseDto Product(string description = "Body de algodón") => new()
    {
        Id = 7,
        Name = "Body azul",
        Description = description,
        Price = 40000,
        DiscountPercent = 10,
        CategoryName = "Bodys",
        InStock = true,
        CatalogMainUrl = "https://img.test/catalogo.jpg",
        Media =
        {
            new ProductMediaResponseDto { Url = "https://img.test/2.jpg", MediaType = MediaType.Image, DisplayOrder = 2 },
            new ProductMediaResponseDto { Url = "https://img.test/1.jpg", MediaType = MediaType.Image, DisplayOrder = 1 },
        },
    };

    // ─── Producto ────────────────────────────────────────────

    [Fact]
    public async Task ProductExecuteAsync_ProductoVisible_DevuelveEtiquetasYDatosEstructurados()
    {
        _products.GetByIdAsync(7, true, Arg.Any<CancellationToken>()).Returns(Product());

        var result = await ProductUseCase().ExecuteAsync("7");

        Assert.Equal(200, result.StatusCode);
        Assert.Contains("<title data-seo>Body azul | Tisoro</title>", result.Html);
        Assert.Contains("og:image\" content=\"https://img.test/1.jpg\"", result.Html);

        var json = Regex.Match(result.Html, "<script data-seo type=\"application/ld\\+json\">(.*?)</script>").Groups[1].Value;
        using var doc = JsonDocument.Parse(json);
        var offer = doc.RootElement.GetProperty("offers");
        Assert.Equal(36000m, offer.GetProperty("price").GetDecimal());
        Assert.Equal("COP", offer.GetProperty("priceCurrency").GetString());
        Assert.Equal("https://schema.org/InStock", offer.GetProperty("availability").GetString());
        Assert.Equal("https://tisoro.com/producto/7", doc.RootElement.GetProperty("url").GetString());
    }

    [Fact]
    public async Task ProductExecuteAsync_SinDominio_JsonLdSinUrlNula()
    {
        _products.GetByIdAsync(7, true, Arg.Any<CancellationToken>()).Returns(Product());
        var useCase = new GetProductSeoPageUseCase(new GetProductByIdUseCase(_products), _shell, new SeoOptions());

        var result = await useCase.ExecuteAsync("7");

        Assert.DoesNotContain("\"url\":null", result.Html);
    }

    [Fact]
    public async Task ProductExecuteAsync_SinDescripcion_ArmaUnaConNombreYPrecio()
    {
        _products.GetByIdAsync(7, true, Arg.Any<CancellationToken>()).Returns(Product(description: "  "));

        var result = await ProductUseCase().ExecuteAsync("7");

        Assert.Matches("name=\"description\" content=\"Body azul en Bodys\\. .*36\\.000", result.Html);
    }

    [Fact]
    public async Task ProductExecuteAsync_ProductoNoVisible_Devuelve404ConNoIndex()
    {
        _products.GetByIdAsync(7, true, Arg.Any<CancellationToken>()).Returns((ProductResponseDto?)null);

        var result = await ProductUseCase().ExecuteAsync("7");

        Assert.Equal(404, result.StatusCode);
        Assert.Contains("noindex", result.Html);
        Assert.Contains("<div id=\"root\">", result.Html);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("7/extra")]
    [InlineData("-1")]
    public async Task ProductExecuteAsync_IdInvalido_Devuelve404SinConsultar(string rawId)
    {
        var result = await ProductUseCase().ExecuteAsync(rawId);

        Assert.Equal(404, result.StatusCode);
        await _products.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default, default);
    }

    // ─── Categoría ───────────────────────────────────────────

    [Fact]
    public async Task CategoryExecuteAsync_Subcategoria_TituloYDescripcionConLaPrincipal()
    {
        var result = await CategoryUseCase().ExecuteAsync("bodys-nina", onSale: false, page: 1);

        Assert.Equal(200, result.StatusCode);
        Assert.Contains("<title data-seo>Bodys | Tisoro</title>", result.Html);
        Assert.Contains("content=\"Compra bodys de niña en Tisoro.", result.Html);
        Assert.Contains("href=\"https://tisoro.com/categoria/bodys-nina\"", result.Html);
    }

    [Fact]
    public async Task CategoryExecuteAsync_OfertasPagina2_CanonicalConFiltros()
    {
        var result = await CategoryUseCase().ExecuteAsync("nina", onSale: true, page: 2);

        Assert.Contains("Sale Niña - Página 2 | Tisoro", result.Html);
        Assert.Contains("href=\"https://tisoro.com/categoria/nina?sale=1&amp;page=2\"", result.Html);
    }

    [Fact]
    public async Task CategoryExecuteAsync_CategoriaPrincipal_DescripcionConRopaPara()
    {
        var result = await CategoryUseCase().ExecuteAsync("nina", onSale: false, page: 1);

        Assert.Contains("content=\"Compra ropa para niña en Tisoro.", result.Html);
    }

    [Fact]
    public async Task CategoryExecuteAsync_SlugInexistente_Devuelve404ConNoIndex()
    {
        var result = await CategoryUseCase().ExecuteAsync("no-existe", onSale: false, page: 1);

        Assert.Equal(404, result.StatusCode);
        Assert.Contains("noindex", result.Html);
    }

    // ─── Sitemap y robots ────────────────────────────────────

    [Fact]
    public async Task SitemapExecuteAsync_IncluyeInicioCategoriasYProductosVisibles()
    {
        _products.GetVisibleIdsAsync(Arg.Any<CancellationToken>()).Returns(new List<int> { 7, 9 });
        var useCase = new GetSitemapUseCase(_products, new GetCategoryTreeUseCase(_categories));

        var xml = await useCase.ExecuteAsync("https://tisoro.com");

        Assert.Contains("encoding=\"utf-8\"", xml);
        Assert.Contains("<loc>https://tisoro.com/</loc>", xml);
        Assert.Contains("<loc>https://tisoro.com/categoria/nina</loc>", xml);
        Assert.Contains("<loc>https://tisoro.com/categoria/bodys-nina</loc>", xml);
        Assert.Contains("<loc>https://tisoro.com/producto/7</loc>", xml);
        Assert.Contains("<loc>https://tisoro.com/producto/9</loc>", xml);
    }

    [Fact]
    public void RobotsExecute_BloqueaPrivadasYApuntaAlSitemap()
    {
        var robots = new GetRobotsTxtUseCase().Execute("https://tisoro.com");

        Assert.Contains("Disallow: /admin/", robots);
        Assert.Contains("Disallow: /cuenta/", robots);
        Assert.Contains("Sitemap: https://tisoro.com/sitemap.xml", robots);
    }
}
