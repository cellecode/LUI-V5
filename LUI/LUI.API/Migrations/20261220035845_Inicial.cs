using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LUI.API.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "empresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    Logo = table.Column<string>(type: "text", nullable: true),
                    Endereco = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Telefone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "escalas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Turno = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    Status = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PublicadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_escalas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "registros_custo_mensal",
                columns: table => new
                {
                    Mes = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Avarias = table.Column<int>(type: "integer", nullable: false),
                    Custo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registros_custo_mensal", x => x.Mes);
                });

            migrationBuilder.CreateTable(
                name: "registros_horas_extras_mensal",
                columns: table => new
                {
                    Mes = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registros_horas_extras_mensal", x => x.Mes);
                });

            migrationBuilder.CreateTable(
                name: "rotas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Setor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rotas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tarefas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Responsavel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Prazo = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarefas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tarefas_administracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Prazo = table.Column<DateOnly>(type: "date", nullable: false),
                    Observacao = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Responsavel = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Prioridade = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EnviadoVia = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    FeitoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CriadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarefas_administracao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Matricula = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    SenhaHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PrimeiroAcesso = table.Column<bool>(type: "boolean", nullable: false),
                    VersaoToken = table.Column<int>(type: "integer", nullable: false),
                    Perfil = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Cargo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    FotoUrl = table.Column<string>(type: "text", nullable: true),
                    Xp = table.Column<int>(type: "integer", nullable: false),
                    Cpf = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "veiculos_manutencao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Placa = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Equipamento = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Defeito = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    RegistradoEm = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veiculos_manutencao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "horas_extras_setor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Mes = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Setor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Horas = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horas_extras_setor", x => x.Id);
                    table.ForeignKey(
                        name: "fk_horas_extras_setor_mes",
                        column: x => x.Mes,
                        principalTable: "registros_horas_extras_mensal",
                        principalColumn: "Mes",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rota_pontos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RotaId = table.Column<int>(type: "integer", nullable: false),
                    Ordem = table.Column<int>(type: "integer", nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Endereco = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rota_pontos", x => x.Id);
                    table.ForeignKey(
                        name: "fk_rota_pontos_rota",
                        column: x => x.RotaId,
                        principalTable: "rotas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "alertas_motorista",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    OperacaoId = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Motorista = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    MatriculaMotorista = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Placa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Rota = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LidaTrafego = table.Column<bool>(type: "boolean", nullable: false),
                    CienteAdministracao = table.Column<bool>(type: "boolean", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "conversas_chat",
                columns: table => new
                {
                    MotoristaId = table.Column<int>(type: "integer", nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UltimaMensagem = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LidaTrafegoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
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
                });

            migrationBuilder.CreateTable(
                name: "escala_linhas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EscalaId = table.Column<int>(type: "integer", nullable: false),
                    Ordem = table.Column<int>(type: "integer", nullable: false),
                    Fiscal = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CondutorId = table.Column<int>(type: "integer", nullable: true),
                    Condutor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Placa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TipoVeiculo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Setor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Destinacao = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Saida = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    Chegada = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    Peso1 = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Peso2 = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_escala_linhas", x => x.Id);
                    table.ForeignKey(
                        name: "fk_escala_linhas_condutor",
                        column: x => x.CondutorId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_escala_linhas_escala",
                        column: x => x.EscalaId,
                        principalTable: "escalas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "eventos_pontos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Setor = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    Regra = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Pontos = table.Column<int>(type: "integer", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Chave = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Em = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos_pontos", x => x.Id);
                    table.ForeignKey(
                        name: "fk_eventos_pontos_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "operacoes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Motorista = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    MatriculaMotorista = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Placa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TipoVeiculo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Rota = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Horario = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    HorarioRetorno = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    Status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Alerta = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    AlertaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Progresso = table.Column<int>(type: "integer", nullable: false),
                    IniciadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    FinalizadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    PontosColetaJson = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operacoes", x => x.Id);
                    table.ForeignKey(
                        name: "fk_operacoes_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "viagens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    OperacaoId = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Motorista = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    MatriculaMotorista = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Placa = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TipoVeiculo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Local = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Rota = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Inicio = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Fim = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DistanciaKm = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    PesoColetadoKg = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Observacoes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ChecklistEnviadoEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PontosRanking = table.Column<int>(type: "integer", nullable: false),
                    ComprovanteBafometro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ChecklistJson = table.Column<string>(type: "text", nullable: false),
                    ObservacoesChecklistJson = table.Column<string>(type: "text", nullable: false),
                    RequerimentoJson = table.Column<string>(type: "text", nullable: true),
                    AgentesJson = table.Column<string>(type: "text", nullable: false),
                    FotosJson = table.Column<string>(type: "text", nullable: false),
                    GanhosJson = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_viagens", x => x.Id);
                    table.ForeignKey(
                        name: "fk_viagens_usuario",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "mensagens_chat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MotoristaId = table.Column<int>(type: "integer", nullable: false),
                    Autor = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    AutorId = table.Column<int>(type: "integer", nullable: false),
                    Texto = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    EnviadaEm = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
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
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_escala_linhas_CondutorId",
                table: "escala_linhas",
                column: "CondutorId");

            migrationBuilder.CreateIndex(
                name: "IX_escala_linhas_EscalaId",
                table: "escala_linhas",
                column: "EscalaId");

            migrationBuilder.CreateIndex(
                name: "IX_eventos_pontos_Chave",
                table: "eventos_pontos",
                column: "Chave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_eventos_pontos_Setor_Em",
                table: "eventos_pontos",
                columns: new[] { "Setor", "Em" });

            migrationBuilder.CreateIndex(
                name: "IX_eventos_pontos_UsuarioId",
                table: "eventos_pontos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_horas_extras_setor_Mes_Setor",
                table: "horas_extras_setor",
                columns: new[] { "Mes", "Setor" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_mensagens_chat_MotoristaId_EnviadaEm",
                table: "mensagens_chat",
                columns: new[] { "MotoristaId", "EnviadaEm" });

            migrationBuilder.CreateIndex(
                name: "IX_operacoes_UsuarioId_Status",
                table: "operacoes",
                columns: new[] { "UsuarioId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_rota_pontos_RotaId",
                table: "rota_pontos",
                column: "RotaId");

            migrationBuilder.CreateIndex(
                name: "IX_rotas_Nome",
                table: "rotas",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_Cpf",
                table: "usuarios",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_Matricula",
                table: "usuarios",
                column: "Matricula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_veiculos_manutencao_Placa",
                table: "veiculos_manutencao",
                column: "Placa");

            migrationBuilder.CreateIndex(
                name: "IX_viagens_OperacaoId",
                table: "viagens",
                column: "OperacaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_viagens_UsuarioId_Fim",
                table: "viagens",
                columns: new[] { "UsuarioId", "Fim" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alertas_motorista");

            migrationBuilder.DropTable(
                name: "empresa");

            migrationBuilder.DropTable(
                name: "escala_linhas");

            migrationBuilder.DropTable(
                name: "eventos_pontos");

            migrationBuilder.DropTable(
                name: "horas_extras_setor");

            migrationBuilder.DropTable(
                name: "mensagens_chat");

            migrationBuilder.DropTable(
                name: "operacoes");

            migrationBuilder.DropTable(
                name: "registros_custo_mensal");

            migrationBuilder.DropTable(
                name: "rota_pontos");

            migrationBuilder.DropTable(
                name: "tarefas");

            migrationBuilder.DropTable(
                name: "tarefas_administracao");

            migrationBuilder.DropTable(
                name: "veiculos_manutencao");

            migrationBuilder.DropTable(
                name: "viagens");

            migrationBuilder.DropTable(
                name: "escalas");

            migrationBuilder.DropTable(
                name: "registros_horas_extras_mensal");

            migrationBuilder.DropTable(
                name: "conversas_chat");

            migrationBuilder.DropTable(
                name: "rotas");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
