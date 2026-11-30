using PaginaVentasNet.Api.Modules.Cart.Domain;

namespace PaginaVentasNet.Api.Modules.Cart.Application.Dtos;

/// <summary>Filtro por tipo de dueño en la lista de carritos del admin.</summary>
public enum AdminCartTypeFilter
{
    All,
    User,
    Guest
}

/// <summary>Orden de la lista de carritos del admin. Todos son descendentes.</summary>
public enum AdminCartSortBy
{
    LastActivity,
    Total,
    Created
}

/// <summary>Filtros de la lista de carritos del admin.</summary>
public class AdminSearchCartsDto
{
    public AdminCartTypeFilter Type { get; set; } = AdminCartTypeFilter.All;

    /// <summary>Solo carritos con al menos un item. Por defecto true.</summary>
    public bool WithItems { get; set; } = true;

    /// <summary>Solo carritos sin actividad hace al menos este número de días.</summary>
    public int? InactiveDays { get; set; }

    /// <summary>Busca en el email, nombre o apellido del usuario. Excluye los carritos de invitado.</summary>
    public string? Search { get; set; }

    public AdminCartSortBy SortBy { get; set; } = AdminCartSortBy.LastActivity;

    public int Page { get; set; } = 1;
}

/// <summary>Fila de la lista de carritos del admin.</summary>
public class AdminCartListItemDto
{
    public int Id { get; set; }
    public CartOwnerType Type { get; set; }
    public int? UsuarioId { get; set; }
    public string? UsuarioEmail { get; set; }
    public string? UsuarioNombre { get; set; }
    public int ItemsCount { get; set; }
    public int Units { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>Detalle de un carrito para el admin. No incluye el token del invitado.</summary>
public class AdminCartDetailDto : AdminCartListItemDto
{
    public List<AdminCartItemDto> Items { get; set; } = new();
}

/// <summary>
/// Item del carrito con el estado actual de su variante,
/// para saber si el cliente podrá comprarlo.
/// </summary>
public class AdminCartItemDto : CartItemResponseDto
{
    public int CurrentStock { get; set; }

    /// <summary>La variante está activa y su producto es visible en la tienda.</summary>
    public bool IsAvailable { get; set; }

    public bool ExceedsStock => Quantity > CurrentStock;
}

/// <summary>Métricas de los carritos con items.</summary>
public class AdminCartSummaryDto
{
    public int ActiveCarts { get; set; }
    public int UserCarts { get; set; }
    public int GuestCarts { get; set; }

    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageValue { get; set; }

    public decimal UserCartsValue { get; set; }
    public decimal UserCartsAverageValue { get; set; }
    public decimal GuestCartsValue { get; set; }
    public decimal GuestCartsAverageValue { get; set; }

    /// <summary>Días sin actividad a partir de los cuales un carrito cuenta como abandonado.</summary>
    public int AbandonedDays { get; set; }
    public int AbandonedCarts { get; set; }
    public decimal AbandonedValue { get; set; }
}

/// <summary>Filtros de la demanda de variantes en carritos.</summary>
public class AdminSearchCartDemandDto
{
    /// <summary>Busca en el nombre del producto o en el SKU.</summary>
    public string? Search { get; set; }

    /// <summary>Solo variantes con más unidades en carritos que stock.</summary>
    public bool OnlyShortage { get; set; }

    public int Page { get; set; } = 1;
}

/// <summary>Una variante con las unidades que hay en carritos frente a su stock actual.</summary>
public class CartDemandItemDto
{
    public int VariantId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public string? SizeName { get; set; }
    public string? ColorName { get; set; }
    public string Sku { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    /// <summary>Número de carritos que tienen la variante.</summary>
    public int CartsCount { get; set; }
    public int UnitsInCarts { get; set; }
    public int CurrentStock { get; set; }

    /// <summary>Unidades en carritos que no alcanzaría a cubrir el stock actual.</summary>
    public int Shortage => Math.Max(0, UnitsInCarts - CurrentStock);
}
