using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace PaginaVentasNet.Api.Modules.Home.Application.Dtos;

/// <summary>
/// Imagen para celular de un medio de banner. Se envía como multipart/form-data.
/// </summary>
public class SetHomeSectionItemMobileDto
{
    [Required(ErrorMessage = "El archivo es obligatorio.")]
    public IFormFile File { get; set; } = null!;

    /// <summary>
    /// Formato en que se entrega la imagen: "4:5" o "9:16". Si no llega, se usa "4:5".
    /// </summary>
    public string? Aspect { get; set; }
}
