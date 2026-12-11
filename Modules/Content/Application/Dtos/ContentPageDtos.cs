using System.ComponentModel.DataAnnotations;
using PaginaVentasNet.Api.Modules.Content.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Content.Application.Dtos;

/// <summary>Un texto completo (página pública o edición en el admin).</summary>
public class ContentPageDto
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public ContentGroup Group { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public bool IsSystem { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>Enlace del footer: sin el cuerpo, que puede ser largo.</summary>
public class ContentPageLinkDto
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public ContentGroup Group { get; set; }
}

public class CreateContentPageDto
{
    [Required(ErrorMessage = "La dirección (slug) es obligatoria.")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "El título es obligatorio.")]
    public string Title { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public ContentGroup Group { get; set; }

    public bool IsPublished { get; set; } = true;
}

public class UpdateContentPageDto
{
    [Required(ErrorMessage = "La dirección (slug) es obligatoria.")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "El título es obligatorio.")]
    public string Title { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    /// <summary>Grupo del footer. En los textos de sistema debe ser el mismo que ya tienen.</summary>
    public ContentGroup Group { get; set; }

    public bool IsPublished { get; set; }
}

/// <summary>Sube o baja una página un puesto dentro de su grupo.</summary>
public class MoveContentPageDto
{
    [RegularExpression("^(up|down)$", ErrorMessage = "La dirección debe ser 'up' o 'down'.")]
    public string Direction { get; set; } = string.Empty;
}
