using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tato.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class UsuariosSinEstudioNiRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Estudios_EstudioId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_EstudioId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "EstudioId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Roles",
                table: "Usuarios");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EstudioId",
                table: "Usuarios",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "Roles",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Los recupera de Integrantes, antes de volver a exigir que el estudio exista. Con EXEC, porque en un script SQL
            // Server no deja usar una columna en el mismo bloque que la crea.
            migrationBuilder.Sql(
                """
                EXEC(N'UPDATE u SET u.EstudioId = i.EstudioId, u.Roles = i.Roles
                FROM Usuarios u JOIN Integrantes i ON i.UsuarioId = u.Id;');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_EstudioId",
                table: "Usuarios",
                column: "EstudioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Estudios_EstudioId",
                table: "Usuarios",
                column: "EstudioId",
                principalTable: "Estudios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
