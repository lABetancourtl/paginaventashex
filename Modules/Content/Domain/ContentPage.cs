using System.Text.RegularExpressions;
using PaginaVentasNet.Api.Modules.Content.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Content.Domain;

/// <summary>
/// Un texto editable de la tienda: una página del footer (Sobre nosotros, políticas...)
/// o una pestaña del detalle de producto (Envíos, Devoluciones). El cuerpo va en Markdown.
/// Las filas de sistema las necesita la tienda: se editan, pero no se borran ni cambian de grupo o slug.
/// </summary>
public class ContentPage
{
    public const int MaxSlugLength = 80;
    public const int MaxTitleLength = 120;
    public const int MaxBodyLength = 50_000;

    private static readonly Regex SlugFormat = new(@"^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.Compiled);

    public int Id { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public ContentGroup Group { get; private set; }

    /// <summary>Orden dentro de su grupo (en el footer), de arriba hacia abajo.</summary>
    public int SortOrder { get; private set; }

    public bool IsPublished { get; private set; }
    public bool IsSystem { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private ContentPage() { }

    /// <summary>Crea una página del footer. Las del grupo Product solo las crea la migración.</summary>
    public static ContentPage Create(string slug, string title, string body, ContentGroup group, int sortOrder, bool isPublished)
    {
        if (!Enum.IsDefined(group) || group == ContentGroup.Product)
            throw new ArgumentException("Las páginas nuevas van en Sobre la marca, Ayuda o Legal.");

        if (sortOrder < 1)
            throw new ArgumentException("El orden debe ser mayor a cero.");

        return new ContentPage
        {
            Slug = NormalizeSlug(slug),
            Title = NormalizeTitle(title),
            Body = NormalizeBody(body),
            Group = group,
            SortOrder = sortOrder,
            IsPublished = isPublished,
            IsSystem = false,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string slug, string title, string body, bool isPublished)
    {
        var cleanSlug = NormalizeSlug(slug);
        if (IsSystem && cleanSlug != Slug)
            throw new InvalidOperationException("La dirección de este texto no se puede cambiar: la usa la tienda.");

        if (IsSystem && !isPublished)
            throw new InvalidOperationException("Este texto lo usa la tienda y no se puede ocultar.");

        Slug = cleanSlug;
        Title = NormalizeTitle(title);
        Body = NormalizeBody(body);
        IsPublished = isPublished;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>Lo mueve a otro grupo del footer, al final de la lista.</summary>
    public void MoveToGroup(ContentGroup group, int sortOrder)
    {
        if (IsSystem)
            throw new InvalidOperationException("Este texto lo usa la tienda y no se puede cambiar de grupo.");
        if (!Enum.IsDefined(group) || group == ContentGroup.Product)
            throw new ArgumentException("Las páginas van en Sobre la marca, Ayuda o Legal.");

        Group = group;
        SetSortOrder(sortOrder);
    }

    public void SetSortOrder(int order)
    {
        if (order < 1)
            throw new ArgumentException("El orden debe ser mayor a cero.");
        SortOrder = order;
    }

    public void EnsureDeletable()
    {
        if (IsSystem)
            throw new InvalidOperationException("Este texto lo usa la tienda y no se puede borrar.");
    }

    private static string NormalizeSlug(string slug)
    {
        var clean = (slug ?? string.Empty).Trim().ToLowerInvariant();
        if (clean.Length == 0)
            throw new ArgumentException("La dirección (slug) es obligatoria.");
        if (clean.Length > MaxSlugLength)
            throw new ArgumentException($"La dirección no puede superar {MaxSlugLength} caracteres.");
        if (!SlugFormat.IsMatch(clean))
            throw new ArgumentException("La dirección solo puede tener letras minúsculas sin tilde, números y guiones (ej: sobre-nosotros).");
        return clean;
    }

    private static string NormalizeTitle(string title)
    {
        var clean = (title ?? string.Empty).Trim();
        if (clean.Length == 0)
            throw new ArgumentException("El título es obligatorio.");
        if (clean.Length > MaxTitleLength)
            throw new ArgumentException($"El título no puede superar {MaxTitleLength} caracteres.");
        return clean;
    }

    private static string NormalizeBody(string body)
    {
        var clean = (body ?? string.Empty).Trim();
        if (clean.Length > MaxBodyLength)
            throw new ArgumentException($"El contenido no puede superar {MaxBodyLength} caracteres.");
        return clean;
    }
}
