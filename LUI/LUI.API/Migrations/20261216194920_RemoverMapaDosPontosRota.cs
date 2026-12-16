using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LUI.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoverMapaDosPontosRota : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mapa",
                table: "rota_pontos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Mapa",
                table: "rota_pontos",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
