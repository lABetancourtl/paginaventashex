using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Infrastructure;

public class StoreSettingsConfiguration : IEntityTypeConfiguration<StoreSettings>
{
    public void Configure(EntityTypeBuilder<StoreSettings> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.CompanyName).HasMaxLength(StoreSettings.MaxTextLength);
        builder.Property(s => s.Nit).HasMaxLength(StoreSettings.MaxTextLength);
        builder.Property(s => s.Address).HasMaxLength(StoreSettings.MaxTextLength);
        builder.Property(s => s.Email).HasMaxLength(StoreSettings.MaxTextLength);
        builder.Property(s => s.WhatsappNumber).HasMaxLength(StoreSettings.MaxTextLength);
        builder.Property(s => s.FacebookUrl).HasMaxLength(StoreSettings.MaxUrlLength);
        builder.Property(s => s.InstagramUrl).HasMaxLength(StoreSettings.MaxUrlLength);
        builder.Property(s => s.TikTokUrl).HasMaxLength(StoreSettings.MaxUrlLength);
        builder.Property(s => s.YouTubeUrl).HasMaxLength(StoreSettings.MaxUrlLength);
        builder.Property(s => s.SpotifyUrl).HasMaxLength(StoreSettings.MaxUrlLength);
        builder.Property(s => s.UpdatedAtUtc).IsRequired();

        // Última barrera en la base: una sola fila
        builder.ToTable(t => t.HasCheckConstraint("CK_StoreSettings_FilaUnica", "\"Id\" = 1"));

        // Valores iniciales (los provisionales que tenía el frontend)
        builder.HasData(new
        {
            Id = StoreSettings.SingletonId,
            CompanyName = "Tisoro S.A.S.",
            Nit = "000.000.000-0",
            Address = "Armenia, Quindío, Colombia",
            Email = "contacto@tisoro.com",
            WhatsappNumber = "573000000000",
            FacebookUrl = "https://www.facebook.com/",
            InstagramUrl = "https://www.instagram.com/",
            TikTokUrl = "https://www.tiktok.com/",
            YouTubeUrl = "https://www.youtube.com/",
            SpotifyUrl = "https://open.spotify.com/",
            UpdatedAtUtc = ContentSeed.SeededAtUtc
        });
    }
}
