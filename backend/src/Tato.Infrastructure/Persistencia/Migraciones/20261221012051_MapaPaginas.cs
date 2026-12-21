using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tato.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class MapaPaginas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Mapa_Latitud",
                table: "PaginasPublicas",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mapa_Link",
                table: "PaginasPublicas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Mapa_Longitud",
                table: "PaginasPublicas",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Mapa_Zoom",
                table: "PaginasPublicas",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mapa_Latitud",
                table: "PaginasPublicas");

            migrationBuilder.DropColumn(
                name: "Mapa_Link",
                table: "PaginasPublicas");

            migrationBuilder.DropColumn(
                name: "Mapa_Longitud",
                table: "PaginasPublicas");

            migrationBuilder.DropColumn(
                name: "Mapa_Zoom",
                table: "PaginasPublicas");
        }
    }
}
