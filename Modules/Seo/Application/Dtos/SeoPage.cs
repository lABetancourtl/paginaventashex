namespace PaginaVentasNet.Api.Modules.Seo.Application.Dtos;

/// <summary>
/// Etiquetas SEO de una página de la tienda.
/// </summary>
/// <param name="Title">Título sin el nombre de la tienda (se agrega solo). Null: solo el nombre de la tienda.</param>
/// <param name="Description">Texto para la meta description y la vista previa al compartir.</param>
/// <param name="Path">Ruta de la página para la URL canónica (ej: "/producto/12").</param>
/// <param name="ImageUrl">URL absoluta de la imagen para la vista previa.</param>
/// <param name="Type">Tipo Open Graph: "website" o "product".</param>
/// <param name="NoIndex">true para páginas que no deben salir en buscadores (ej: producto inexistente).</param>
/// <param name="JsonLd">Datos estructurados (schema.org) ya serializados como JSON.</param>
public record SeoPage(
    string? Title,
    string Description,
    string? Path,
    string? ImageUrl = null,
    string Type = "website",
    bool NoIndex = false,
    string? JsonLd = null);

/// <summary>HTML listo para enviar y el código HTTP con el que se responde.</summary>
public record SeoHtmlResult(string Html, int StatusCode);
