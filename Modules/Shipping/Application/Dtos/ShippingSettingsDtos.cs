using System.ComponentModel.DataAnnotations;

namespace PaginaVentasNet.Api.Modules.Shipping.Application.Dtos;

public class ShippingSettingsDto
{
    public decimal? FreeShippingThreshold { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public class UpdateShippingSettingsDto
{
    /// <summary>Null = sin envío gratis.</summary>
    [Range(0, 1_000_000_000, ErrorMessage = "El monto para envío gratis no es válido.")]
    public decimal? FreeShippingThreshold { get; set; }
}
