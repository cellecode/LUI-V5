using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LUI.API.Migrations
{
    /// <inheritdoc />
    public partial class EscalaCondutorPorChave : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CondutorId",
                table: "escala_linhas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_escala_linhas_CondutorId",
                table: "escala_linhas",
                column: "CondutorId");

            migrationBuilder.AddForeignKey(
                name: "fk_escala_linhas_condutor",
                table: "escala_linhas",
                column: "CondutorId",
                principalTable: "usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Escalas que ja existiam: liga a linha ao motorista cujo nome e igual ao texto
            // do condutor (a collation do MySQL ignora caixa e acento). So liga quando ha
            // exatamente um motorista com esse nome; as demais ficam so com o texto.
            migrationBuilder.Sql(@"
                UPDATE escala_linhas l
                JOIN (
                    SELECT MIN(Id) AS Id, TRIM(Nome) AS Nome
                    FROM usuarios
                    WHERE Perfil = 'motorista'
                    GROUP BY TRIM(Nome)
                    HAVING COUNT(*) = 1
                ) u ON u.Nome = TRIM(l.Condutor)
                SET l.CondutorId = u.Id
                WHERE l.CondutorId IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_escala_linhas_condutor",
                table: "escala_linhas");

            migrationBuilder.DropIndex(
                name: "IX_escala_linhas_CondutorId",
                table: "escala_linhas");

            migrationBuilder.DropColumn(
                name: "CondutorId",
                table: "escala_linhas");
        }
    }
}
