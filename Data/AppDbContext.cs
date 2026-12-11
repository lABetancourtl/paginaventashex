using PaginaVentasNet.Api.Modules.Content.Domain;
using PaginaVentasNet.Api.Modules.Shipping.Domain;
using PaginaVentasNet.Api.Modules.Shipping.Infrastructure;
using PaginaVentasNet.Api.Modules.Content.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Cart.Infrastructure;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Categories;
using PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Products;
using PaginaVentasNet.Api.Modules.Geography.Domain;
using PaginaVentasNet.Api.Modules.Geography.Infrastructure;
using PaginaVentasNet.Api.Modules.Identity.Domain;
using PaginaVentasNet.Api.Modules.Identity.Infrastructure;
using PaginaVentasNet.Api.Modules.Identity.Infrastructure.Otp;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Infrastructure;
using PaginaVentasNet.Api.Modules.Payments.Domain;
using PaginaVentasNet.Api.Modules.Payments.Infrastructure;
using PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Variants;
using PaginaVentasNet.Api.Modules.Catalog.Infrastructure.Inventory;
using PaginaVentasNet.Api.Modules.Home.Domain;
using PaginaVentasNet.Api.Modules.Home.Infrastructure;

namespace PaginaVentasNet.Api.Data;

/// <summary>
/// Contexto de base de datos para la aplicación.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<ProductMedia> ProductMedia { get; set; }
    public DbSet<Size> Sizes { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }
    public DbSet<HomeSection> HomeSections { get; set; }
    public DbSet<HomeSectionItem> HomeSectionItems { get; set; }
    public DbSet<HomeSectionProduct> HomeSectionProducts { get; set; }
    public DbSet<OtpCode> OtpCodes { get; set; }
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Municipio> Municipios { get; set; }
    public DbSet<Direccion> Direcciones { get; set; }
    public DbSet<ShoppingCart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; } 
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; } 
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    public DbSet<StoreSettings> StoreSettings { get; set; }
    public DbSet<ContentPage> ContentPages { get; set; }
    public DbSet<ShippingSettings> ShippingSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new ProductMediaConfiguration());
        modelBuilder.ApplyConfiguration(new SizeConfiguration());
        modelBuilder.ApplyConfiguration(new ColorConfiguration());
        modelBuilder.ApplyConfiguration(new ProductVariantConfiguration());
        modelBuilder.ApplyConfiguration(new StockMovementConfiguration());
        modelBuilder.ApplyConfiguration(new HomeSectionConfiguration());
        modelBuilder.ApplyConfiguration(new HomeSectionItemConfiguration());
        modelBuilder.ApplyConfiguration(new HomeSectionProductConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new OtpConfiguration());
        modelBuilder.ApplyConfiguration(new DepartamentoConfiguration());
        modelBuilder.ApplyConfiguration(new MunicipioConfiguration());
        modelBuilder.ApplyConfiguration(new DireccionConfiguration());
        modelBuilder.ApplyConfiguration(new CartConfiguration());
        modelBuilder.ApplyConfiguration(new CartItemConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new StoreSettingsConfiguration());
        modelBuilder.ApplyConfiguration(new ContentPageConfiguration());
        modelBuilder.ApplyConfiguration(new ShippingSettingsConfiguration());
    }
}