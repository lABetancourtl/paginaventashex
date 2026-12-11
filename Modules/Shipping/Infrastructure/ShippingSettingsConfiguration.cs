using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaginaVentasNet.Api.Modules.Shipping.Domain;

namespace PaginaVentasNet.Api.Modules.Shipping.Infrastructure;

public class ShippingSettingsConfiguration : IEntityTypeConfiguration<ShippingSettings>
{
    public void Configure(EntityTypeBuilder<ShippingSettings> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.FreeShippingThreshold).HasColumnType("decimal(18,2)");
        builder.Property(s => s.UpdatedAtUtc).IsRequired();

        // Última barrera en la base: una sola fila y monto no negativo.
        // La fila inicial la crea la migración copiando el monto que había en StoreSettings
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ShippingSettings_FilaUnica", "\"Id\" = 1");
            t.HasCheckConstraint("CK_ShippingSettings_EnvioGratisNoNegativo",
                "\"FreeShippingThreshold\" IS NULL OR \"FreeShippingThreshold\" >= 0");
        });
    }
}
