using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PaginaVentasNet.Api.Modules.Cart.Infrastructure;

public class CartConfiguration : IEntityTypeConfiguration<Domain.ShoppingCart>
{
    public void Configure(EntityTypeBuilder<Domain.ShoppingCart> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Ignore(c => c.IsGuest);

        builder.HasIndex(c => c.UsuarioId)
            .IsUnique()
            .HasFilter("\"UsuarioId\" IS NOT NULL");

        builder.HasIndex(c => c.GuestToken)
            .IsUnique()
            .HasFilter("\"GuestToken\" IS NOT NULL");

        // Índice para la limpieza de carritos de invitado abandonados
        builder.HasIndex(c => c.UpdatedAtUtc);

        // Un carrito pertenece a un usuario o a un invitado, nunca a ambos ni a ninguno
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Carts_Owner",
            "(\"UsuarioId\" IS NOT NULL AND \"GuestToken\" IS NULL) OR (\"UsuarioId\" IS NULL AND \"GuestToken\" IS NOT NULL)"));

        builder.HasMany(c => c.Items)
            .WithOne()
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
