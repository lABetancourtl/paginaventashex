using System.ComponentModel.DataAnnotations;

namespace PaginaVentasNet.Api.Modules.Content.Application.Dtos;

/// <summary>Configuración de la tienda tal como la ven la tienda y el admin.</summary>
public class StoreSettingsDto
{
    public string? CompanyName { get; set; }
    public string? Nit { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? TikTokUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public string? SpotifyUrl { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>Reemplaza toda la configuración: un campo que no se envía queda vacío.</summary>
public class UpdateStoreSettingsDto
{
    public string? CompanyName { get; set; }
    public string? Nit { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? TikTokUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public string? SpotifyUrl { get; set; }
}
