using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CanchasReservas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddComplejoServicioRelacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Servicios",
                table: "Complejos");

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    IdServicio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.IdServicio);
                });

            migrationBuilder.CreateTable(
                name: "ComplejoServicios",
                columns: table => new
                {
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    IdComplejo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplejoServicios", x => new { x.IdComplejo, x.IdServicio });
                    table.ForeignKey(
                        name: "FK_ComplejoServicios_Complejos_IdComplejo",
                        column: x => x.IdComplejo,
                        principalTable: "Complejos",
                        principalColumn: "IdComplejo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComplejoServicios_Servicios_IdServicio",
                        column: x => x.IdServicio,
                        principalTable: "Servicios",
                        principalColumn: "IdServicio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComplejoServicios_IdServicio",
                table: "ComplejoServicios",
                column: "IdServicio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComplejoServicios");

            migrationBuilder.DropTable(
                name: "Servicios");

            migrationBuilder.AddColumn<int>(
                name: "Servicios",
                table: "Complejos",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
