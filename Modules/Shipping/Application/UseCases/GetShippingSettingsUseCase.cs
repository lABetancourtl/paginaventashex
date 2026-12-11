using PaginaVentasNet.Api.Modules.Shipping.Application.Dtos;
using PaginaVentasNet.Api.Modules.Shipping.Application.Ports;
using PaginaVentasNet.Api.Modules.Shipping.Domain;

namespace PaginaVentasNet.Api.Modules.Shipping.Application.UseCases;

/// <summary>Devuelve las reglas de envío. Si la fila aún no existe, sin envío gratis.</summary>
public class GetShippingSettingsUseCase
{
    private readonly IShippingSettingsRepository _repository;

    public GetShippingSettingsUseCase(IShippingSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<ShippingSettingsDto> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _repository.GetAsync(cancellationToken) ?? ShippingSettings.CreateDefault();
        return ToDto(settings);
    }

    internal static ShippingSettingsDto ToDto(ShippingSettings s) => new()
    {
        FreeShippingThreshold = s.FreeShippingThreshold,
        UpdatedAtUtc = s.UpdatedAtUtc
    };
}
