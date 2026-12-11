using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Shipping.Application.Dtos;
using PaginaVentasNet.Api.Modules.Shipping.Application.Ports;
using PaginaVentasNet.Api.Modules.Shipping.Domain;

namespace PaginaVentasNet.Api.Modules.Shipping.Application.UseCases;

/// <summary>Cambia las reglas de envío. Crea la fila si aún no existe.</summary>
public class UpdateShippingSettingsUseCase
{
    private readonly IShippingSettingsRepository _repository;

    public UpdateShippingSettingsUseCase(IShippingSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<ShippingSettingsDto> ExecuteAsync(UpdateShippingSettingsDto dto)
    {
        var settings = await _repository.GetAsync();
        if (settings is null)
        {
            settings = ShippingSettings.CreateDefault();
            await _repository.AddAsync(settings);
        }

        try
        {
            settings.SetFreeShipping(dto.FreeShippingThreshold);
        }
        catch (ArgumentException ex)
        {
            throw new AppException("SHIPPING_SETTINGS_VALIDATION", ex.Message, 400);
        }

        await _repository.SaveChangesAsync();
        return GetShippingSettingsUseCase.ToDto(settings);
    }
}
