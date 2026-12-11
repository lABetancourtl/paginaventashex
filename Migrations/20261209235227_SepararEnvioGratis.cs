using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaginaVentasNet.Api.Migrations
{
    /// <summary>
    /// Mueve el monto de envío gratis de StoreSettings (contenido) a su propia tabla ShippingSettings,
    /// conservando el valor que ya tenía la tienda.
    /// </summary>
    public partial class SepararEnvioGratis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShippingSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    FreeShippingThreshold = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingSettings", x => x.Id);
                    table.CheckConstraint("CK_ShippingSettings_EnvioGratisNoNegativo", "\"FreeShippingThreshold\" IS NULL OR \"FreeShippingThreshold\" >= 0");
                    table.CheckConstraint("CK_ShippingSettings_FilaUnica", "\"Id\" = 1");
                });

            // Copia el monto actual antes de borrar la columna (150.000 si no había configuración)
            migrationBuilder.Sql("""
                INSERT INTO "ShippingSettings" ("Id", "FreeShippingThreshold", "UpdatedAtUtc")
                SELECT 1, COALESCE((SELECT "FreeShippingThreshold" FROM "StoreSettings" WHERE "Id" = 1),
                                   CASE WHEN EXISTS (SELECT 1 FROM "StoreSettings" WHERE "Id" = 1) THEN NULL ELSE 150000 END),
                       NOW() AT TIME ZONE 'UTC';
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_StoreSettings_EnvioGratisNoNegativo",
                table: "StoreSettings");

            migrationBuilder.DropColumn(
                name: "FreeShippingThreshold",
                table: "StoreSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FreeShippingThreshold",
                table: "StoreSettings",
                type: "numeric(18,2)",
                nullable: true);

            // Devuelve el monto a StoreSettings antes de borrar la tabla
            migrationBuilder.Sql("""
                UPDATE "StoreSettings"
                SET "FreeShippingThreshold" = (SELECT "FreeShippingThreshold" FROM "ShippingSettings" WHERE "Id" = 1)
                WHERE "Id" = 1;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_StoreSettings_EnvioGratisNoNegativo",
                table: "StoreSettings",
                sql: "\"FreeShippingThreshold\" IS NULL OR \"FreeShippingThreshold\" >= 0");

            migrationBuilder.DropTable(
                name: "ShippingSettings");
        }
    }
}
