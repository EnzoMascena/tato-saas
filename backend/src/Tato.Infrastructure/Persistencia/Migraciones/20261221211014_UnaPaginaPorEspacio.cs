using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tato.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class UnaPaginaPorEspacio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Sin TatuadorId, lo de un tatuador quedaría en la página del estudio. Todo tatuador tiene su perfil: si hay
            // alguno, se frena acá y no cambia nada (D-79).
            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [Tatuadores]) THROW 51000, N'Hay perfiles de tatuador. Antes hay que pasar cada uno a su propio espacio (D-79).', 1;");

            migrationBuilder.DropIndex(
                name: "IX_PaginasPublicas_EstudioId",
                table: "PaginasPublicas");

            migrationBuilder.DropIndex(
                name: "IX_PaginasPublicas_TatuadorId",
                table: "PaginasPublicas");

            migrationBuilder.DropColumn(
                name: "TatuadorId",
                table: "Publicaciones");

            migrationBuilder.DropColumn(
                name: "TatuadorId",
                table: "PaginasPublicas");

            // Las que ya existen son de un estudio: el control de arriba asegura que no hay otras.
            migrationBuilder.AddColumn<bool>(
                name: "EsDelEstudio",
                table: "PaginasPublicas",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaginasPublicas_EstudioId",
                table: "PaginasPublicas",
                column: "EstudioId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PaginasPublicas_EstudioId",
                table: "PaginasPublicas");

            migrationBuilder.DropColumn(
                name: "EsDelEstudio",
                table: "PaginasPublicas");

            migrationBuilder.AddColumn<Guid>(
                name: "TatuadorId",
                table: "Publicaciones",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TatuadorId",
                table: "PaginasPublicas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaginasPublicas_EstudioId",
                table: "PaginasPublicas",
                column: "EstudioId",
                unique: true,
                filter: "[TatuadorId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PaginasPublicas_TatuadorId",
                table: "PaginasPublicas",
                column: "TatuadorId",
                unique: true,
                filter: "[TatuadorId] IS NOT NULL");
        }
    }
}
