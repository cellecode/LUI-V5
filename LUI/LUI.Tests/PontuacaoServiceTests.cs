using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class PontuacaoServiceTests
    {
        // 16/12/2026 15:00 em Brasilia (quarta-feira)
        private static readonly DateTime Agora = new(2026, 12, 16, 18, 0, 0, DateTimeKind.Utc);

        private readonly PontuacaoRepositoryFalso _repositorio = new();
        private readonly PontuacaoService _service;
        private readonly Usuario _kelvin = new() { Id = 2, Nome = "Kelvin", Matricula = "565.272181", Perfil = Perfis.AgenteTrafego };
        private readonly Usuario _ana = new() { Id = 4, Nome = "Ana", Matricula = "111", Perfil = Perfis.AgenteTrafego };

        public PontuacaoServiceTests()
        {
            _repositorio.Usuarios.AddRange(new[] { _kelvin, _ana,
                new Usuario { Id = 3, Nome = "Josenildo", Matricula = "232", Perfil = Perfis.Motorista } });
            _service = new PontuacaoService(_repositorio, () => Agora);
        }

        [Fact]
        public async Task Conceder_soma_xp_e_nao_pontua_a_mesma_acao_duas_vezes()
        {
            await _service.Conceder(2, RegrasPontos.TarefaSetor, "tarefa:1");
            await _service.Conceder(2, RegrasPontos.TarefaSetor, "tarefa:1");
            await _service.Conceder(2, RegrasPontos.TarefaGestor, "tarefa-adm:1");

            Assert.Equal(400, _kelvin.Xp);
            Assert.Equal(2, _repositorio.Eventos.Count);
        }

        [Fact]
        public void Nivel_sobe_a_cada_500_xp()
        {
            _kelvin.Xp = 1150;
            var s = _kelvin.ParaSessaoDto();

            Assert.Equal(3, s.Nivel);
            Assert.Equal(150, s.Xp);
            Assert.Equal(500, s.XpProximoNivel);
        }

        [Fact]
        public async Task Estatisticas_contam_tarefas_da_semana_pontos_do_mes_e_conquistas()
        {
            await _service.Conceder(2, RegrasPontos.TarefaSetor, "tarefa:1");
            await _service.Conceder(2, RegrasPontos.TarefaGestor, "tarefa-adm:1");
            _repositorio.Eventos.Add(new EventoPontos
            {
                UsuarioId = 2,
                Setor = "trafego",
                Regra = RegrasPontos.TarefaSetor,
                Pontos = 100,
                Chave = "tarefa:velha",
                Em = new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc)
            });

            var e = await _service.Estatisticas(2, Perfis.AgenteTrafego);

            Assert.Equal(2, e.TarefasSemanais);
            Assert.Equal(400, e.Pontuacao);
            Assert.Contains(e.Conquistas, c => c.Id == "primeira-tarefa");
            Assert.Contains(e.Conquistas, c => c.Id == "tarefa-gestor");
            Assert.Contains(e.Conquistas, c => c.Id == "lider-mes");
        }

        [Fact]
        public async Task Ranking_ordena_por_pontos_e_desempata_por_quem_chegou_primeiro()
        {
            _repositorio.Eventos.Add(new EventoPontos { UsuarioId = 4, Setor = "trafego", Pontos = 100, Chave = "a", Em = Agora.AddHours(-2) });
            _repositorio.Eventos.Add(new EventoPontos { UsuarioId = 2, Setor = "trafego", Pontos = 100, Chave = "b", Em = Agora.AddHours(-1) });

            var r = await _service.Ranking("trafego", 2, Perfis.AgenteTrafego);

            Assert.Equal("2026-12", r.Mes);
            Assert.Equal(new[] { "Ana", "Kelvin" }, r.Itens.Select(i => i.Nome));
            Assert.True(r.Itens[1].Eu);
            Assert.Equal(100, r.Itens[1].PontosHoje);
        }

        [Fact]
        public async Task Cada_perfil_so_ve_o_ranking_do_seu_setor()
        {
            await Assert.ThrowsAsync<AcessoNegadoException>(() => _service.Ranking("motoristas", 2, Perfis.AgenteTrafego));
            Assert.Single((await _service.Ranking("motoristas", 1, Perfis.Administrador)).Itens);
        }
    }
}
