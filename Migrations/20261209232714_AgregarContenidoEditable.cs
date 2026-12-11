using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaginaVentasNet.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarContenidoEditable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContentPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    Group = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StoreSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    FreeShippingThreshold = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    CompanyName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Nit = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    WhatsappNumber = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FacebookUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    InstagramUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TikTokUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    YouTubeUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SpotifyUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreSettings", x => x.Id);
                    table.CheckConstraint("CK_StoreSettings_EnvioGratisNoNegativo", "\"FreeShippingThreshold\" IS NULL OR \"FreeShippingThreshold\" >= 0");
                    table.CheckConstraint("CK_StoreSettings_FilaUnica", "\"Id\" = 1");
                });

            migrationBuilder.InsertData(
                table: "ContentPages",
                columns: new[] { "Id", "Body", "Group", "IsPublished", "IsSystem", "Slug", "SortOrder", "Title", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "Pronto publicaremos esta información.", "About", true, false, "sobre-nosotros", 1, "Sobre nosotros", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Pronto publicaremos esta información.", "About", true, false, "nuestra-historia", 2, "Nuestra historia", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Pronto publicaremos esta información.", "About", true, false, "trabaja-con-nosotros", 3, "Trabaja con nosotros", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "## Cambios\nTienes **30 días calendario** desde que recibes tu pedido para solicitar un cambio de talla o de prenda.\n\n## Garantías\nTienes **60 días calendario** desde que recibes tu pedido para solicitar la garantía por defectos de fabricación.\n\n## Devolución de dinero\nTienes **5 días hábiles** desde que recibes tu pedido para solicitar la devolución del dinero.\n\n> Por higiene, los bodys y las medias no tienen cambio ni devolución, pero sí garantía.", "Help", true, false, "cambios-y-devoluciones", 1, "Cambios y devoluciones", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "Pronto publicaremos esta información.", "Help", true, false, "terminos-y-condiciones", 2, "Términos y condiciones", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "- Envío gratis en compras desde **$150.000** a todo el país.\n- En compras menores, el valor del envío depende de tu ubicación y se calcula al finalizar la compra.\n- Los pedidos se despachan en un máximo de **2 días hábiles**.\n- Recibirás un correo con el número de guía para hacer seguimiento a tu pedido.", "Help", true, false, "politica-de-envios", 3, "Política de envíos", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "Pronto publicaremos esta información.", "Help", true, false, "preguntas-frecuentes", 4, "Preguntas frecuentes", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "Pronto publicaremos esta información.", "Legal", true, false, "politica-de-privacidad", 1, "Política de privacidad", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, "Pronto publicaremos esta información.", "Legal", true, false, "tratamiento-de-datos", 2, "Tratamiento de datos", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, "- Envío gratis en compras desde **$150.000** a todo el país.\n- En compras menores, el valor del envío depende de tu ubicación y se calcula en el checkout.\n- Los pedidos se despachan en un máximo de 2 días hábiles.\n- Recibirás un correo con el número de guía para hacer seguimiento a tu pedido.", "Product", true, true, "producto-envios", 1, "Envíos", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, "**Cambios:** tienes 30 días calendario desde que recibes tu pedido para solicitar un cambio de talla o de prenda.\n\n**Garantías:** tienes 60 días calendario desde que recibes tu pedido para solicitar la garantía por defectos de fabricación.\n\n**Devolución de dinero:** tienes 5 días hábiles desde que recibes tu pedido para solicitar la devolución del dinero.\n\n**Importante:** por higiene, los bodys y las medias no tienen cambio ni devolución, pero sí garantía.", "Product", true, true, "producto-devoluciones", 2, "Devoluciones y garantías", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "StoreSettings",
                columns: new[] { "Id", "Address", "CompanyName", "Email", "FacebookUrl", "FreeShippingThreshold", "InstagramUrl", "Nit", "SpotifyUrl", "TikTokUrl", "UpdatedAtUtc", "WhatsappNumber", "YouTubeUrl" },
                values: new object[] { 1, "Armenia, Quindío, Colombia", "Tisoro S.A.S.", "contacto@tisoro.com", "https://www.facebook.com/", 150000m, "https://www.instagram.com/", "000.000.000-0", "https://open.spotify.com/", "https://www.tiktok.com/", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "573000000000", "https://www.youtube.com/" });

            // Las filas sembradas llevan Id fijo: se avanza el contador de identidad para que
            // la primera página creada desde el admin no choque con ellas
            migrationBuilder.Sql(
                "SELECT setval(pg_get_serial_sequence('\"ContentPages\"', 'Id'), (SELECT MAX(\"Id\") FROM \"ContentPages\"));");

            migrationBuilder.CreateIndex(
                name: "IX_ContentPages_Group_SortOrder",
                table: "ContentPages",
                columns: new[] { "Group", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ContentPages_Slug",
                table: "ContentPages",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentPages");

            migrationBuilder.DropTable(
                name: "StoreSettings");
        }
    }
}
