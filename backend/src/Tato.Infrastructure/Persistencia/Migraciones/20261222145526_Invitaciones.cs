using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tato.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Invitaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SeFueEn",
                table: "Integrantes",
                type: "datetimeoffset",
                nullable: true);

            // Los integrantes que ya existen son los dueños de cada espacio, y no se sabe cuándo se sumaron: llevan la fecha
            // de la migración, en UTC. La fecha 0001-01-01 que pone EF no es real.
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SeSumoEn",
                table: "Integrantes",
                type: "datetimeoffset",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.CreateTable(
                name: "Invitaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstudioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadaPor = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HuellaCodigo = table.Column<string>(type: "char(64)", unicode: false, fixedLength: true, maxLength: 64, nullable: false),
                    CreadaEn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    VenceEn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UsadaEn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UsadaPor = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invitaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invitaciones_Estudios_EstudioId",
                        column: x => x.EstudioId,
                        principalTable: "Estudios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invitaciones_Usuarios_CreadaPor",
                        column: x => x.CreadaPor,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invitaciones_Usuarios_UsadaPor",
                        column: x => x.UsadaPor,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invitaciones_CreadaPor",
                table: "Invitaciones",
                column: "CreadaPor");

            migrationBuilder.CreateIndex(
                name: "IX_Invitaciones_EstudioId",
                table: "Invitaciones",
                column: "EstudioId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitaciones_HuellaCodigo",
                table: "Invitaciones",
                column: "HuellaCodigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invitaciones_UsadaPor",
                table: "Invitaciones",
                column: "UsadaPor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Invitaciones");

            migrationBuilder.DropColumn(
                name: "SeFueEn",
                table: "Integrantes");

            migrationBuilder.DropColumn(
                name: "SeSumoEn",
                table: "Integrantes");
        }
    }
}
