using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zairo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SupportCategory_SlaNullable_AndMaps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_support_categories_support_slas_SlaId",
                table: "support_categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_support_slas",
                table: "support_slas");

            migrationBuilder.RenameTable(
                name: "support_slas",
                newName: "slas");

            migrationBuilder.RenameColumn(
                name: "TiempoRespuestaHoras",
                table: "slas",
                newName: "HorasRespuesta");

            migrationBuilder.RenameColumn(
                name: "TiempoResolucionHoras",
                table: "slas",
                newName: "HorasResolucion");

            migrationBuilder.AlterColumn<Guid>(
                name: "SlaId",
                table: "support_categories",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "support_categories",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "support_categories",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "slas",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_slas",
                table: "slas",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "ix_supportcat_nombre",
                table: "support_categories",
                column: "Nombre");

            migrationBuilder.AddForeignKey(
                name: "FK_support_categories_slas_SlaId",
                table: "support_categories",
                column: "SlaId",
                principalTable: "slas",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_support_categories_slas_SlaId",
                table: "support_categories");

            migrationBuilder.DropIndex(
                name: "ix_supportcat_nombre",
                table: "support_categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_slas",
                table: "slas");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "support_categories");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "support_categories");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "slas");

            migrationBuilder.RenameTable(
                name: "slas",
                newName: "support_slas");

            migrationBuilder.RenameColumn(
                name: "HorasRespuesta",
                table: "support_slas",
                newName: "TiempoRespuestaHoras");

            migrationBuilder.RenameColumn(
                name: "HorasResolucion",
                table: "support_slas",
                newName: "TiempoResolucionHoras");

            migrationBuilder.AlterColumn<Guid>(
                name: "SlaId",
                table: "support_categories",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_support_slas",
                table: "support_slas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_support_categories_support_slas_SlaId",
                table: "support_categories",
                column: "SlaId",
                principalTable: "support_slas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
