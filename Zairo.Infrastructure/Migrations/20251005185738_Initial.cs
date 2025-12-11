using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zairo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "eventos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FechaInicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FechaFin = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UbicacionPublica = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    UbicacionSecreta = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Aforo = table.Column<int>(type: "integer", nullable: false),
                    EsU18 = table.Column<bool>(type: "boolean", nullable: false),
                    Es18Mas = table.Column<bool>(type: "boolean", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ticket_tiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Cupo = table.Column<int>(type: "integer", nullable: false),
                    Vendidos = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Estado = table.Column<int>(type: "integer", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Abre = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Cierra = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_tiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_tiers_eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_eventos_Slug",
                table: "eventos",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_tiers_EventoId",
                table: "ticket_tiers",
                column: "EventoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_tiers");

            migrationBuilder.DropTable(
                name: "eventos");
        }
    }
}
