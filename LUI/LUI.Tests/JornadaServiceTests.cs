using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class JornadaServiceTests
    {
        // 16/12/2026 05:55 em Brasilia
        private static readonly DateTime Agora = new(2026, 12, 16, 8, 55, 0, DateTimeKind.Utc);

        private readonly JornadaRepositoryFalso _repositorio = new();
        private readonly UsuarioRepositoryFalso _usuarios = new();
        private readonly VeiculoRepositoryFalso _veiculos = new();
        private readonly PontuacaoServiceFalso _pontos = new();
        private readonly RotaService _rotas = new(new RotaRepositoryFalso());
        private readonly JornadaService _service;
        private DateTime _relogio = Agora;   // avanca para o fim da jornada nos testes

        public JornadaServiceTests()
        {
            _usuarios.Itens.Add(new Usuario { Id = 3, Nome = "Josenildo", Matricula = "232.950521", Perfil = Perfis.Motorista });
            _service = new JornadaService(_repositorio, _usuarios, _veiculos, _pontos, _rotas, () => _relogio);
        }

        private static NovaJornadaDTO Checkin(string? id = "o-1") => new()
        {
            Id = id, Placa = "ABC-3134", TipoVeiculo = "Toco", Rota = "boca da mata",
            Horario = "06:00", HorarioRetorno = "12:00", IniciadaEm = Agora
        };

        private FimJornadaDTO Fim(DateTime fim, string? defeitoRetorno = null)
        {
            _relogio = fim;
            return FimDto(fim, defeitoRetorno);
        }

        private static FimJornadaDTO FimDto(DateTime fim, string? defeitoRetorno) => new()
        {
            ChecklistEntrada = new() { ["freios"] = "ok", ["farois"] = "ok" },
            ChecklistRetorno = defeitoRetorno == null
                ? new() { ["freios"] = "ok", ["limpeza"] = "ok" }
                : new() { [defeitoRetorno] = "defeito", ["limpeza"] = "ok" },
            Pontos = new() { new() { Nome = "P1", Rua = "Rua A", Foto = "data:image/jpeg;base64,AAA" } },
            Agentes = new() { "José Gomez", "Alejandro Sanz" },
            ComprovanteBafometro = "bafometro.jpg",
            FinalizadaEm = fim
        };

        [Fact]
        public async Task Checkin_abre_a_jornada_com_os_dados_da_escala()
        {
            var op = await _service.Checkin(3, Checkin());

            Assert.Equal("o-1", op.Id);
            Assert.Equal(StatusOperacao.Checkin, op.Status);
            Assert.Equal("Josenildo", op.Motorista);
            Assert.Equal("ABC-3134", op.Placa);
            Assert.Equal("o-1", (await _service.MinhaJornada(3))!.Id);
        }

        [Fact]
        public async Task Rota_cadastrada_depois_do_checkin_chega_na_jornada_ate_o_primeiro_ponto_coletado()
        {
            var op = await _service.Checkin(3, Checkin());
            Assert.Empty(op.PontosColeta);

            await _rotas.Criar(new RotaEntradaDTO { Nome = "Rota Boca da Mata", Setor = "boca da mata", Pontos = new()
            {
                new() { Nome = "Praça", Endereco = "Rua A" }
            }});
            var agora = await _service.MinhaJornada(3);
            Assert.Equal("Praça", Assert.Single(agora!.PontosColeta).Nome);

            // Depois do primeiro ponto coletado, a lista nao muda mais.
            await _service.AtualizarProgresso(op.Id, 3, 50);
            var rota = (await _rotas.Listar()).Single();
            await _rotas.Atualizar(rota.Id, new RotaEntradaDTO { Nome = rota.Nome, Setor = rota.Setor, Pontos = new()
            {
                new() { Nome = "Feira", Endereco = "Rua B" },
                new() { Nome = "Mercado", Endereco = "Rua C" }
            }});
            Assert.Equal("Praça", Assert.Single((await _service.MinhaJornada(3))!.PontosColeta).Nome);
        }

        [Fact]
        public async Task Checkin_traz_os_pontos_da_rota_do_setor()
        {
            await _rotas.Criar(new RotaEntradaDTO { Nome = "Rota Boca da Mata", Setor = "boca da mata", Pontos = new()
            {
                new() { Nome = "Praça", Endereco = "Rua A" },
                new() { Nome = "Feira", Endereco = "Rua B" }
            }});

            var op = await _service.Checkin(3, Checkin());

            Assert.Equal(new[] { "Praça", "Feira" }, op.PontosColeta.Select(p => p.Nome));
            Assert.Equal("Rua B", op.PontosColeta[1].Rua);
        }

        [Fact]
        public async Task Checkin_repetido_devolve_o_mesmo_e_segundo_checkin_e_recusado()
        {
            await _service.Checkin(3, Checkin());
            Assert.Equal("o-1", (await _service.Checkin(3, Checkin())).Id);   // reenvio offline
            await Assert.ThrowsAsync<ConflitoException>(() => _service.Checkin(3, Checkin("o-2")));
        }

        [Fact]
        public async Task Progresso_coloca_em_rota()
        {
            await _service.Checkin(3, Checkin());
            var op = await _service.AtualizarProgresso("o-1", 3, 50);
            Assert.Equal(StatusOperacao.EmRota, op.Status);
            Assert.Equal(50, op.Progresso);
        }

        [Fact]
        public async Task Finalizar_no_horario_da_todos_os_pontos_e_gera_a_viagem()
        {
            await _service.Checkin(3, Checkin());
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));   // 11:55 em Brasilia

            Assert.Equal(StatusOperacao.Concluido, r.Operacao.Status);
            Assert.Equal(370, r.Pontos.Sum(p => p.Pontos));
            Assert.Equal(4, _pontos.Concedidos.Count);
            Assert.Null(await _service.MinhaJornada(3));

            var v = Assert.Single(await _service.MinhasViagens(3));
            Assert.Equal(370, v.PontosRanking);
            Assert.Equal(new[] { "José Gomez", "Alejandro Sanz" }, v.Agentes);
            Assert.Single(v.Fotos);
            Assert.Contains(v.Checklist, s => s.Etapa == "ida" && s.Itens.Any(i => i.Pergunta == "Freios" && i.Resposta == "conforme"));
            Assert.Empty(_veiculos.Registros);
        }

        [Fact]
        public async Task Finalizar_atrasado_com_defeito_novo_perde_pontos_e_abre_manutencao_grave()
        {
            await _service.Checkin(3, Checkin());
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(8), defeitoRetorno: "freios"));   // 13:55

            Assert.Equal(new[] { "jornada-concluida", "saida-no-horario" }, r.Pontos.Select(p => p.Regra));
            var m = Assert.Single(_veiculos.Registros);
            Assert.Equal("ABC3134", m.Placa);
            Assert.Equal(GravidadeDefeito.Grave, m.Gravidade);
        }

        [Fact]
        public async Task Finalizar_duas_vezes_nao_pontua_de_novo()
        {
            await _service.Checkin(3, Checkin());
            await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));

            Assert.Equal(370, r.Pontos.Sum(p => p.Pontos));
            Assert.Equal(4, _pontos.Concedidos.Count);
            Assert.Single(_repositorio.Viagens);
        }

        [Fact]
        public async Task Alerta_de_acidente_atendido_rende_pontos_ao_trafego()
        {
            await _service.Checkin(3, Checkin());
            var a = await _service.EnviarAlerta(3, AlertaOperacao.Acidente);
            Assert.Equal("acidente", a.Operacao!.Alerta);

            var op = await _service.AtenderChamado("o-1", 2, new OperacaoParcialDTO());
            Assert.Null(op.Alerta);
            Assert.Equal((2, RegrasPontos.ChamadoAcidente), (_pontos.Concedidos[0].UsuarioId, _pontos.Concedidos[0].Regra));
        }

        [Fact]
        public async Task Outro_motorista_nao_mexe_na_jornada()
        {
            await _service.Checkin(3, Checkin());
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarProgresso("o-1", 99, 10));
        }
    }
}
