using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Content.Application.Dtos;
using PaginaVentasNet.Api.Modules.Content.Application.Ports;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Application.UseCases;

/// <summary>
/// Reemplaza la configuración de la tienda. Crea la fila si aún no existe.
/// </summary>
public class UpdateStoreSettingsUseCase
{
    private readonly IStoreSettingsRepository _repository;

    public UpdateStoreSettingsUseCase(IStoreSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<StoreSettingsDto> ExecuteAsync(UpdateStoreSettingsDto dto)
    {
        var settings = await _repository.GetAsync();
        if (settings is null)
        {
            settings = StoreSettings.CreateDefault();
            await _repository.AddAsync(settings);
        }

        try
        {
            settings.Update(
                dto.CompanyName,
                dto.Nit,
                dto.Address,
                dto.Email,
                dto.WhatsappNumber,
                dto.FacebookUrl,
                dto.InstagramUrl,
                dto.TikTokUrl,
                dto.YouTubeUrl,
                dto.SpotifyUrl);
        }
        catch (ArgumentException ex)
        {
            throw new AppException("STORE_SETTINGS_VALIDATION", ex.Message, 400);
        }

        await _repository.SaveChangesAsync();
        return GetStoreSettingsUseCase.ToDto(settings);
    }
}
