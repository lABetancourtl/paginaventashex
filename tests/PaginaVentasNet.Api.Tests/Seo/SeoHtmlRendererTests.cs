using PaginaVentasNet.Api.Modules.Seo.Application;
using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;

namespace PaginaVentasNet.Api.Tests.Seo;

public class SeoHtmlRendererTests
{
    public const string Shell = """
        <html><head>
        <title data-seo>Tisoro</title>
        <meta data-seo name="description" content="Por defecto" />
        <!--seo-->
        </head><body><div id="root"></div></body></html>
        """;

    private static readonly SeoOptions Options = new() { SiteUrl = "https://tisoro.com" };

    [Fact]
    public void Render_PaginaNormal_PoneTituloDescripcionCanonicalYOpenGraph()
    {
        var html = SeoHtmlRenderer.Render(Shell, new SeoPage("Body azul", "Body de algodón", "/producto/7",
            ImageUrl: "https://img.test/1.jpg", Type: "product"), Options);

        Assert.Contains("<title data-seo>Body azul | Tisoro</title>", html);
        Assert.Contains("name=\"description\" content=\"Body de algodón\"", html);
        Assert.Contains("rel=\"canonical\" href=\"https://tisoro.com/producto/7\"", html);
        Assert.Contains("property=\"og:image\" content=\"https://img.test/1.jpg\"", html);
        Assert.Contains("property=\"og:type\" content=\"product\"", html);
        Assert.DoesNotContain("Por defecto", html);
        Assert.DoesNotContain(SeoHtmlRenderer.Marker, html);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(html, "<title"));
    }

    [Fact]
    public void Render_TextoConHtml_LoCodifica()
    {
        var html = SeoHtmlRenderer.Render(Shell,
            new SeoPage("<script>alert(1)</script>", "\"><img src=x onerror=alert(1)>", "/producto/1"), Options);

        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.DoesNotContain("<img src=x", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public void Render_TituloConSignoPesos_NoLoInterpretaComoReemplazo()
    {
        var html = SeoHtmlRenderer.Render(Shell, new SeoPage("Oferta $0 envío", "x", "/"), Options);

        Assert.Contains("Oferta $0 envío | Tisoro", html);
    }

    [Fact]
    public void Render_SinDominio_NoPoneCanonical()
    {
        var html = SeoHtmlRenderer.Render(Shell, new SeoPage("Body", "x", "/producto/1"), new SeoOptions());

        Assert.DoesNotContain("canonical", html);
        Assert.DoesNotContain("og:url", html);
    }

    [Fact]
    public void Render_NoIndex_SoloPoneRobotsYTitulo()
    {
        var html = SeoHtmlRenderer.Render(Shell, new SeoPage("No encontrado", "x", null, NoIndex: true), Options);

        Assert.Contains("name=\"robots\" content=\"noindex, nofollow\"", html);
        Assert.DoesNotContain("og:", html);
        Assert.DoesNotContain("name=\"description\"", html);
    }

    [Fact]
    public void Render_SinMarcador_InsertaAntesDelCierreDelHead()
    {
        var html = SeoHtmlRenderer.Render("<html><head><title>X</title></head><body></body></html>",
            new SeoPage("Body", "Desc", "/"), Options);

        Assert.Matches("(?s)og:title.*</head>", html);
    }

    [Fact]
    public void ToMetaDescription_TextoLargo_RecortaEnPalabraCompleta()
    {
        var text = string.Join(" ", Enumerable.Repeat("palabra", 40));

        var result = SeoHtmlRenderer.ToMetaDescription(text);

        Assert.True(result.Length <= 160);
        Assert.EndsWith("palabra…", result);
    }

    [Fact]
    public void ToMetaDescription_SaltosDeLinea_LosUneEnUnEspacio()
    {
        Assert.Equal("Uno dos tres", SeoHtmlRenderer.ToMetaDescription("Uno\n\n  dos\ttres  "));
    }
}
