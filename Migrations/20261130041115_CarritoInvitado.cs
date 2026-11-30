using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaginaVentasNet.Api.Migrations
{
    /// <inheritdoc />
    public partial class CarritoInvitado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Carts_UsuarioId",
                table: "Carts");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Carts",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<Guid>(
                name: "GuestToken",
                table: "Carts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Carts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            // Los carritos existentes toman su fecha de creación como última actividad
            migrationBuilder.Sql("UPDATE \"Carts\" SET \"UpdatedAtUtc\" = \"CreatedAtUtc\";");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_GuestToken",
                table: "Carts",
                column: "GuestToken",
                unique: true,
                filter: "\"GuestToken\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UpdatedAtUtc",
                table: "Carts",
                column: "UpdatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UsuarioId",
                table: "Carts",
                column: "UsuarioId",
                unique: true,
                filter: "\"UsuarioId\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Carts_Owner",
                table: "Carts",
                sql: "(\"UsuarioId\" IS NOT NULL AND \"GuestToken\" IS NULL) OR (\"UsuarioId\" IS NULL AND \"GuestToken\" IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Los carritos de invitado no tienen usuario: se borran (con sus items, en cascada)
            // antes de volver UsuarioId obligatorio
            migrationBuilder.Sql("DELETE FROM \"Carts\" WHERE \"UsuarioId\" IS NULL;");

            migrationBuilder.DropIndex(
                name: "IX_Carts_GuestToken",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_UpdatedAtUtc",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_UsuarioId",
                table: "Carts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Carts_Owner",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "GuestToken",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Carts");

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Carts",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UsuarioId",
                table: "Carts",
                column: "UsuarioId",
                unique: true);
        }
    }
}
