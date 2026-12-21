using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tato.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class TipoDeEspacio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Todos los que ya existen son estudios (TipoEspacio.Estudio = 1): el 0 que pone EF no es un tipo válido.
            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Estudios",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Estudios");
        }
    }
}
