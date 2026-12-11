using System.Reflection;
using PaginaVentasNet.Api.Modules.Cart.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain;
using PaginaVentasNet.Api.Modules.Catalog.Domain.Enums;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;

namespace PaginaVentasNet.Api.Tests.TestSupport;

/// <summary>
/// Datos de prueba construidos con las fábricas del dominio.
/// Las entidades nacen con Id 0 (lo asigna la base de datos), así que aquí se fija por reflexión.
/// </summary>
public static class TestData
{
    /// <summary>Asigna el Id de una entidad (su setter es privado).</summary>
    public static T WithId<T>(this T entity, int id) where T : class
        => entity.With("Id", id);

    /// <summary>Asigna una propiedad de setter privado, p. ej. la navegación Size o Color de una variante.</summary>
    public static T With<T>(this T entity, string property, object? value) where T : class
    {
        var prop = typeof(T).GetProperty(property, BindingFlags.Public | BindingFlags.Instance)
                   ?? throw new InvalidOperationException($"{typeof(T).Name} no tiene la propiedad {property}.");
        prop.SetValue(entity, value);
        return entity;
    }

    public static ProductVariant NewVariant(
        int id, int productId = 1, int stock = 10, bool active = true, string sku = "SKU-1")
    {
        var variant = ProductVariant.Create(productId, null, null, sku, stock).WithId(id);
        if (!active)
            variant.Deactivate();
        return variant;
    }

    /// <summary>Variante con talla y color, para comprobar el texto que ve el cliente.</summary>
    public static ProductVariant NewVariantWithAttributes(
        int id, int productId, int stock, string sizeName, string colorName)
    {
        return NewVariant(id, productId, stock)
            .With("Size", Size.Create(SizeGroup.Adulto, sizeName, 1))
            .With("Color", Color.Create(colorName));
    }

    /// <summary>Producto activo, con descuento opcional.</summary>
    public static Product NewProduct(int id, decimal price = 100_000m, int? discountPercent = null, string name = "Camiseta")
    {
        var product = Product.Create(name, "Descripción", price, categoryId: 1).WithId(id);
        product.Activate();
        if (discountPercent is int percent)
            product.ApplyDiscount(percent);
        return product;
    }

    public static CartItem NewCartItem(int id, int cartId, int variantId, int quantity, int productId = 1)
        => CartItem.Create(cartId, productId, quantity, variantId).WithId(id);

    public static ShoppingCart NewUserCart(int id, int usuarioId, params CartItem[] items)
        => AddItems(ShoppingCart.CreateForUser(usuarioId).WithId(id), items);

    public static ShoppingCart NewGuestCart(int id, params CartItem[] items)
        => AddItems(ShoppingCart.CreateForGuest().WithId(id), items);

    /// <summary>Pedido en el estado pedido, recorriendo las mismas transiciones que en producción.</summary>
    public static Order NewOrder(int id, int usuarioId, OrderStatus status, params OrderItem[] items)
    {
        var order = Order.Create(usuarioId, "Antioquia", "Medellín", "Calle 1 # 2-3", "Ana").WithId(id);
        order.SetTotal(100_000m);

        switch (status)
        {
            case OrderStatus.Confirmado:
                order.ConfirmPayment();
                break;
            case OrderStatus.Enviado:
                order.ConfirmPayment();
                order.UpdateStatus(OrderStatus.Enviado);
                break;
            case OrderStatus.Cancelado:
                order.Cancel();
                break;
        }

        foreach (var item in items)
            order.Items.Add(item);

        return order;
    }

    public static OrderItem NewOrderItem(int? variantId, int quantity, int productId = 1)
        => OrderItem.Create(0, productId, "Camiseta", 100_000m, quantity, variantId);

    private static ShoppingCart AddItems(ShoppingCart cart, CartItem[] items)
    {
        foreach (var item in items)
            cart.Items.Add(item);
        return cart;
    }
}
