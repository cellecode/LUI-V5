using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LUI.API.Migrations
{
    /// <inheritdoc />
    public partial class AlertasFrotaPrioridade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Frota: pendente/analise viram parado/em manutencao; a gravidade deixa de existir.
            migrationBuilder.Sql("UPDATE veiculos_manutencao SET Status = 'parado' WHERE Status = 'pendente';");
            migrationBuilder.Sql("UPDATE veiculos_manutencao SET Status = 'manutencao' WHERE Status = 'analise';");
            // Prioridades do gestor: "Pouco urgente" passa a se chamar "Secundária".
            migrationBuilder.Sql("UPDATE tarefas_administracao SET Prioridade = 'Secundária' WHERE Prioridade = 'Pouco urgente';");

            migrationBuilder.DropColumn(
                name: "Gravidade",
                table: "veiculos_manutencao");

            migrationBuilder.CreateTable(
                name: "alertas_motorista",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Tipo = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OperacaoId = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Motorista = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MatriculaMotorista = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Placa = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Rota = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    LidaTrafego = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CienteAdministracao = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alertas_motorista", x => x.Id);
                    table.ForeignKey(
                        name: "fk_alertas_motorista_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_alertas_motorista_CriadoEm",
                table: "alertas_motorista",
                column: "CriadoEm");

            migrationBuilder.CreateIndex(
                name: "IX_alertas_motorista_OperacaoId_Tipo",
                table: "alertas_motorista",
                columns: new[] { "OperacaoId", "Tipo" });

            migrationBuilder.CreateIndex(
                name: "IX_alertas_motorista_UsuarioId",
                table: "alertas_motorista",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alertas_motorista");

            migrationBuilder.Sql("UPDATE veiculos_manutencao SET Status = 'pendente' WHERE Status = 'parado';");
            migrationBuilder.Sql("UPDATE veiculos_manutencao SET Status = 'analise' WHERE Status = 'manutencao';");
            migrationBuilder.Sql("UPDATE tarefas_administracao SET Prioridade = 'Pouco urgente' WHERE Prioridade = 'Secundária';");

            migrationBuilder.AddColumn<string>(
                name: "Gravidade",
                table: "veiculos_manutencao",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "simples")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
