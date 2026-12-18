using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LUI.API.Migrations
{
    /// <inheritdoc />
    public partial class ChatMotoristaTrafego : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "conversas_chat",
                columns: table => new
                {
                    MotoristaId = table.Column<int>(type: "int", nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UltimaMensagem = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LidaTrafegoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversas_chat", x => x.MotoristaId);
                    table.ForeignKey(
                        name: "fk_conversas_chat_motorista",
                        column: x => x.MotoristaId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "mensagens_chat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MotoristaId = table.Column<int>(type: "int", nullable: false),
                    Autor = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AutorId = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EnviadaEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mensagens_chat", x => x.Id);
                    table.ForeignKey(
                        name: "fk_mensagens_chat_conversa",
                        column: x => x.MotoristaId,
                        principalTable: "conversas_chat",
                        principalColumn: "MotoristaId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_mensagens_chat_MotoristaId_EnviadaEm",
                table: "mensagens_chat",
                columns: new[] { "MotoristaId", "EnviadaEm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mensagens_chat");

            migrationBuilder.DropTable(
                name: "conversas_chat");
        }
    }
}
