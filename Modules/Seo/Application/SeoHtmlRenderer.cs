using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using PaginaVentasNet.Api.Modules.Seo.Application.Dtos;

namespace PaginaVentasNet.Api.Modules.Seo.Application;

/// <summary>
/// Pone las etiquetas SEO de una página en el index.html del front.
/// Todas llevan el atributo data-seo: al arrancar, el front las quita y desde ahí las maneja React.
/// Los textos vienen del panel admin (nombres, descripciones): todo se codifica para evitar inyectar HTML.
/// </summary>
public static class SeoHtmlRenderer
{
    /// <summary>Marcador del index.html donde van las etiquetas.</summary>
    public const string Marker = "<!--seo-->";

    private const int MaxDescription = 160;

    // Codifica &, <, >, comillas... pero deja las tildes y la ñ legibles
    private static readonly HtmlEncoder Encoder = HtmlEncoder.Create(UnicodeRanges.All);

    private static readonly Regex TitleRegex =
        new(@"<title\b[^>]*>.*?</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex DescriptionRegex =
        new(@"<meta\b[^>]*\bname=""description""[^>]*>\s*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Render(string shell, SeoPage page, SeoOptions options)
    {
        var fullTitle = string.IsNullOrWhiteSpace(page.Title) ? options.SiteName : $"{page.Title} | {options.SiteName}";
        var description = ToMetaDescription(page.Description);
        var url = !string.IsNullOrEmpty(options.SiteUrl) && page.Path is not null ? options.SiteUrl + page.Path : null;

        var tags = new StringBuilder();
        void Meta(string attribute, string key, string value) =>
            tags.Append($"<meta data-seo {attribute}=\"{key}\" content=\"{Encoder.Encode(value)}\" />\n");

        if (page.NoIndex)
        {
            Meta("name", "robots", "noindex, nofollow");
        }
        else
        {
            Meta("name", "description", description);
            if (url is not null)
                tags.Append($"<link data-seo rel=\"canonical\" href=\"{Encoder.Encode(url)}\" />\n");

            // Vista previa al compartir (WhatsApp, Facebook, X...)
            Meta("property", "og:site_name", options.SiteName);
            Meta("property", "og:locale", "es_CO");
            Meta("property", "og:type", page.Type);
            Meta("property", "og:title", fullTitle);
            Meta("property", "og:description", description);
            if (url is not null) Meta("property", "og:url", url);
            if (!string.IsNullOrEmpty(page.ImageUrl)) Meta("property", "og:image", page.ImageUrl);
            Meta("name", "twitter:card", string.IsNullOrEmpty(page.ImageUrl) ? "summary" : "summary_large_image");

            // El JSON ya viene escapado por System.Text.Json ("<" sale como <): no puede cerrar el <script>
            if (!string.IsNullOrEmpty(page.JsonLd))
                tags.Append($"<script data-seo type=\"application/ld+json\">{page.JsonLd}</script>\n");
        }

        var titleTag = $"<title data-seo>{Encoder.Encode(fullTitle)}</title>";

        // Se quita la descripción por defecto: la página trae la suya (o noindex)
        var html = DescriptionRegex.Replace(shell, _ => string.Empty, 1);

        // MatchEvaluator y no texto de reemplazo: así un "$" del contenido no se interpreta
        if (TitleRegex.IsMatch(html))
            html = TitleRegex.Replace(html, _ => titleTag, 1);
        else
            tags.Insert(0, titleTag + "\n");

        if (html.Contains(Marker))
            return ReplaceFirst(html, Marker, tags.ToString());

        // index.html sin marcador (build anterior): antes del cierre del <head>
        var headEnd = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        return headEnd < 0 ? html : html.Insert(headEnd, tags.ToString());
    }

    /// <summary>Quita saltos de línea y espacios dobles, y recorta en una palabra completa. Igual que el front.</summary>
    public static string ToMetaDescription(string text, int max = MaxDescription)
    {
        var clean = Regex.Replace(text, @"\s+", " ").Trim();
        if (clean.Length <= max) return clean;

        var cut = clean[..(max - 1)];
        var lastSpace = cut.LastIndexOf(' ');
        return (lastSpace > max / 2 ? cut[..lastSpace] : cut) + "…";
    }

    private static string ReplaceFirst(string text, string search, string replacement)
    {
        var index = text.IndexOf(search, StringComparison.Ordinal);
        return text[..index] + replacement + text[(index + search.Length)..];
    }
}
