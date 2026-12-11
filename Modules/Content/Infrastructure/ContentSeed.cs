using PaginaVentasNet.Api.Modules.Content.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Content.Infrastructure;

/// <summary>
/// Textos iniciales de la migración: los provisionales que tenía el frontend.
/// El admin los reemplaza por los reales desde el panel.
/// </summary>
internal static class ContentSeed
{
    public static readonly DateTime SeededAtUtc = new(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc);

    private const string Pending = "Pronto publicaremos esta información.";

    public static readonly object[] Pages =
    {
        Page(1, "sobre-nosotros", "Sobre nosotros", ContentGroup.About, 1, Pending),
        Page(2, "nuestra-historia", "Nuestra historia", ContentGroup.About, 2, Pending),
        Page(3, "trabaja-con-nosotros", "Trabaja con nosotros", ContentGroup.About, 3, Pending),

        Page(4, "cambios-y-devoluciones", "Cambios y devoluciones", ContentGroup.Help, 1, """
            ## Cambios
            Tienes **30 días calendario** desde que recibes tu pedido para solicitar un cambio de talla o de prenda.

            ## Garantías
            Tienes **60 días calendario** desde que recibes tu pedido para solicitar la garantía por defectos de fabricación.

            ## Devolución de dinero
            Tienes **5 días hábiles** desde que recibes tu pedido para solicitar la devolución del dinero.

            > Por higiene, los bodys y las medias no tienen cambio ni devolución, pero sí garantía.
            """),
        Page(5, "terminos-y-condiciones", "Términos y condiciones", ContentGroup.Help, 2, Pending),
        Page(6, "politica-de-envios", "Política de envíos", ContentGroup.Help, 3, """
            - Envío gratis en compras desde **$150.000** a todo el país.
            - En compras menores, el valor del envío depende de tu ubicación y se calcula al finalizar la compra.
            - Los pedidos se despachan en un máximo de **2 días hábiles**.
            - Recibirás un correo con el número de guía para hacer seguimiento a tu pedido.
            """),
        Page(7, "preguntas-frecuentes", "Preguntas frecuentes", ContentGroup.Help, 4, Pending),

        Page(8, "politica-de-privacidad", "Política de privacidad", ContentGroup.Legal, 1, Pending),
        Page(9, "tratamiento-de-datos", "Tratamiento de datos", ContentGroup.Legal, 2, Pending),

        // Pestañas del detalle de producto: las usa la tienda, son de sistema
        Page(10, "producto-envios", "Envíos", ContentGroup.Product, 1, """
            - Envío gratis en compras desde **$150.000** a todo el país.
            - En compras menores, el valor del envío depende de tu ubicación y se calcula en el checkout.
            - Los pedidos se despachan en un máximo de 2 días hábiles.
            - Recibirás un correo con el número de guía para hacer seguimiento a tu pedido.
            """, isSystem: true),
        Page(11, "producto-devoluciones", "Devoluciones y garantías", ContentGroup.Product, 2, """
            **Cambios:** tienes 30 días calendario desde que recibes tu pedido para solicitar un cambio de talla o de prenda.

            **Garantías:** tienes 60 días calendario desde que recibes tu pedido para solicitar la garantía por defectos de fabricación.

            **Devolución de dinero:** tienes 5 días hábiles desde que recibes tu pedido para solicitar la devolución del dinero.

            **Importante:** por higiene, los bodys y las medias no tienen cambio ni devolución, pero sí garantía.
            """, isSystem: true),
    };

    private static object Page(int id, string slug, string title, ContentGroup group, int order, string body, bool isSystem = false)
        => new
        {
            Id = id,
            Slug = slug,
            Title = title,
            Body = body.Trim(),
            Group = group,
            SortOrder = order,
            IsPublished = true,
            IsSystem = isSystem,
            UpdatedAtUtc = SeededAtUtc
        };
}
