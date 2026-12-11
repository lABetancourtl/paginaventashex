namespace PaginaVentasNet.Api.Modules.Shipping.Domain;

/// <summary>
/// Reglas de envío de la tienda. Hay una sola fila (Id = 1).
/// Hoy guarda el monto para el envío gratis; aquí irán los costos por ciudad y los tiempos de entrega.
/// </summary>
public class ShippingSettings
{
    public const int SingletonId = 1;

    public int Id { get; private set; }

    /// <summary>Monto desde el que el envío es gratis. Null = la tienda no ofrece envío gratis.</summary>
    public decimal? FreeShippingThreshold { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    private ShippingSettings() { }

    /// <summary>Fila vacía (sin envío gratis), para cuando aún no existe en la base.</summary>
    public static ShippingSettings CreateDefault() => new() { Id = SingletonId, UpdatedAtUtc = DateTime.UtcNow };

    public void SetFreeShipping(decimal? threshold)
    {
        if (threshold is < 0)
            throw new ArgumentException("El monto para envío gratis no puede ser negativo.");

        FreeShippingThreshold = threshold;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
