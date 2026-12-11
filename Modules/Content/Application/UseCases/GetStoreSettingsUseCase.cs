using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>
/// Devuelve la configuración de la tienda (envío gratis, contacto y redes).
/// Si la fila aún no existe, responde con todo vacío.
/// </summary>
public class GetStoreSettingsUseCase
{
    private readonly IStoreSettingsRepository _repository;

    public GetStoreSettingsUseCase(IStoreSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<StoreSettingsDto> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetAsync(cancellationToken) ?? StoreSettings.CreateDefault();
        return ToDto(settings);
    }

    internal static StoreSettingsDto ToDto(StoreSettings s) => new()
    {
        CompanyName = s.CompanyName,
        Nit = s.Nit,
        Address = s.Address,
        Email = s.Email,
        WhatsappNumber = s.WhatsappNumber,
        FacebookUrl = s.FacebookUrl,
        InstagramUrl = s.InstagramUrl,
        TikTokUrl = s.TikTokUrl,
        YouTubeUrl = s.YouTubeUrl,
        SpotifyUrl = s.SpotifyUrl,
        UpdatedAtUtc = s.UpdatedAtUtc
    };
}
