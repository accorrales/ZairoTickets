using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zairo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Evento_ImagenUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "eventos",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "eventos");
        }
    }
}
