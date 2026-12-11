using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaginaVentasNet.Api.Modules.Content.Domain;

namespace PaginaVentasNet.Api.Modules.Content.Infrastructure;

public class ContentPageConfiguration : IEntityTypeConfiguration<ContentPage>
{
    public void Configure(EntityTypeBuilder<ContentPage> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Slug).IsRequired().HasMaxLength(ContentPage.MaxSlugLength);
        builder.HasIndex(p => p.Slug).IsUnique();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(ContentPage.MaxTitleLength);
        builder.Property(p => p.Body).IsRequired().HasColumnType("text");

        builder.Property(p => p.Group)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.SortOrder).IsRequired();
        builder.Property(p => p.IsPublished).IsRequired();
        builder.Property(p => p.IsSystem).IsRequired();
        builder.Property(p => p.UpdatedAtUtc).IsRequired();

        // El orden no es único: el intercambio se guarda en un solo SaveChanges (como en Home)
        builder.HasIndex(p => new { p.Group, p.SortOrder });

        builder.HasData(ContentSeed.Pages);
    }
}
