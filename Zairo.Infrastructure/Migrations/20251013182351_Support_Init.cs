using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zairo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Support_Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "support_notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Mensaje = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Link = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "support_slas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TiempoRespuestaHoras = table.Column<int>(type: "integer", nullable: false),
                    TiempoResolucionHoras = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_slas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "support_specialties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_specialties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "support_tags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "support_categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SlaId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_support_categories_support_slas_SlaId",
                        column: x => x.SlaId,
                        principalTable: "support_slas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "support_user_specialties",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SpecialtyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_user_specialties", x => new { x.UserId, x.SpecialtyId });
                    table.ForeignKey(
                        name: "FK_support_user_specialties_support_specialties_SpecialtyId",
                        column: x => x.SpecialtyId,
                        principalTable: "support_specialties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "support_category_specialties",
                columns: table => new
                {
                    CategoriesId = table.Column<Guid>(type: "uuid", nullable: false),
                    EspecialidadesId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_category_specialties", x => new { x.CategoriesId, x.EspecialidadesId });
                    table.ForeignKey(
                        name: "FK_support_category_specialties_support_categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "support_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_support_category_specialties_support_specialties_Especialid~",
                        column: x => x.EspecialidadesId,
                        principalTable: "support_specialties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "support_category_tags",
                columns: table => new
                {
                    CategoriesId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_category_tags", x => new { x.CategoriesId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_support_category_tags_support_categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "support_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_support_category_tags_support_tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "support_tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "support_tickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Prioridad = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FechaCierre = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SlaRespuestaDeadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    SlaResolucionDeadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CumplioSlaRespuesta = table.Column<bool>(type: "boolean", nullable: true),
                    CumplioSlaResolucion = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_support_tickets_support_categories_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "support_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "support_ticket_assignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    TecnicoId = table.Column<Guid>(type: "uuid", nullable: false),
                    FechaAsignacion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Metodo = table.Column<int>(type: "integer", nullable: false),
                    Justificacion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_ticket_assignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_support_ticket_assignments_support_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "support_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "support_ticket_history",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    Fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    Estado = table.Column<int>(type: "integer", nullable: false),
                    Observacion = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_ticket_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_support_ticket_history_support_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "support_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "support_ticket_attachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketId = table.Column<Guid>(type: "uuid", nullable: false),
                    HistoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_ticket_attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_support_ticket_attachments_support_ticket_history_HistoryId",
                        column: x => x.HistoryId,
                        principalTable: "support_ticket_history",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_support_ticket_attachments_support_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "support_tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_support_categories_SlaId",
                table: "support_categories",
                column: "SlaId");

            migrationBuilder.CreateIndex(
                name: "IX_support_category_specialties_EspecialidadesId",
                table: "support_category_specialties",
                column: "EspecialidadesId");

            migrationBuilder.CreateIndex(
                name: "IX_support_category_tags_TagsId",
                table: "support_category_tags",
                column: "TagsId");

            migrationBuilder.CreateIndex(
                name: "IX_support_ticket_assignments_TicketId",
                table: "support_ticket_assignments",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_support_ticket_attachments_HistoryId",
                table: "support_ticket_attachments",
                column: "HistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_support_ticket_attachments_TicketId",
                table: "support_ticket_attachments",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_support_ticket_history_TicketId",
                table: "support_ticket_history",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_support_tickets_CategoriaId",
                table: "support_tickets",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_support_user_specialties_SpecialtyId",
                table: "support_user_specialties",
                column: "SpecialtyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "support_category_specialties");

            migrationBuilder.DropTable(
                name: "support_category_tags");

            migrationBuilder.DropTable(
                name: "support_notifications");

            migrationBuilder.DropTable(
                name: "support_ticket_assignments");

            migrationBuilder.DropTable(
                name: "support_ticket_attachments");

            migrationBuilder.DropTable(
                name: "support_user_specialties");

            migrationBuilder.DropTable(
                name: "support_tags");

            migrationBuilder.DropTable(
                name: "support_ticket_history");

            migrationBuilder.DropTable(
                name: "support_specialties");

            migrationBuilder.DropTable(
                name: "support_tickets");

            migrationBuilder.DropTable(
                name: "support_categories");

            migrationBuilder.DropTable(
                name: "support_slas");
        }
    }
}
