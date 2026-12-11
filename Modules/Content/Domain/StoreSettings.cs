using System.Text.RegularExpressions;

namespace PaginaVentasNet.Api.Modules.Content.Domain;

/// <summary>
/// Configuración general de la tienda editable desde el admin. Hay una sola fila (Id = 1).
/// Guarda el monto para el envío gratis y los datos de contacto y redes del footer.
/// </summary>
public class StoreSettings
{
    public const int SingletonId = 1;
    public const int MaxTextLength = 200;
    public const int MaxUrlLength = 500;

    public int Id { get; private set; }

    public string? CompanyName { get; private set; }
    public string? Nit { get; private set; }
    public string? Address { get; private set; }
    public string? Email { get; private set; }

    /// <summary>Número de WhatsApp con indicativo, solo dígitos (ej: 573001234567).</summary>
    public string? WhatsappNumber { get; private set; }

    public string? FacebookUrl { get; private set; }
    public string? InstagramUrl { get; private set; }
    public string? TikTokUrl { get; private set; }
    public string? YouTubeUrl { get; private set; }
    public string? SpotifyUrl { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    private StoreSettings() { }

    /// <summary>Fila vacía, para cuando aún no existe en la base.</summary>
    public static StoreSettings CreateDefault() => new() { Id = SingletonId, UpdatedAtUtc = DateTime.UtcNow };

    public void Update(
        string? companyName,
        string? nit,
        string? address,
        string? email,
        string? whatsappNumber,
        string? facebookUrl,
        string? instagramUrl,
        string? tikTokUrl,
        string? youTubeUrl,
        string? spotifyUrl)
    {
        var whatsapp = CleanText(whatsappNumber, "El WhatsApp");
        if (whatsapp is not null && !Regex.IsMatch(whatsapp, @"^\d{7,15}$"))
            throw new ArgumentException("El WhatsApp debe tener solo números, con el indicativo del país (ej: 573001234567).");

        var cleanEmail = CleanText(email, "El email");
        if (cleanEmail is not null && !Regex.IsMatch(cleanEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("El email no es válido.");

        CompanyName = CleanText(companyName, "El nombre de la empresa");
        Nit = CleanText(nit, "El NIT");
        Address = CleanText(address, "La dirección");
        Email = cleanEmail;
        WhatsappNumber = whatsapp;
        FacebookUrl = CleanUrl(facebookUrl, "Facebook");
        InstagramUrl = CleanUrl(instagramUrl, "Instagram");
        TikTokUrl = CleanUrl(tikTokUrl, "TikTok");
        YouTubeUrl = CleanUrl(youTubeUrl, "YouTube");
        SpotifyUrl = CleanUrl(spotifyUrl, "Spotify");
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string? CleanText(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var clean = value.Trim();
        if (clean.Length > MaxTextLength)
            throw new ArgumentException($"{field} no puede superar {MaxTextLength} caracteres.");
        return clean;
    }

    // Solo enlaces web completos (https://...): evita guardar javascript: u otros esquemas
    private static string? CleanUrl(string? value, string network)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var clean = value.Trim();
        if (clean.Length > MaxUrlLength)
            throw new ArgumentException($"El enlace de {network} no puede superar {MaxUrlLength} caracteres.");
        if (!Uri.TryCreate(clean, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException($"El enlace de {network} debe empezar por https://.");
        return clean;
    }
}
