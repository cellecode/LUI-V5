using System.Text.Json;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    // /api/prioridades: as tarefas da administracao vistas pelo inicio do trafego.
    public class PrioridadesTests
    {
        private readonly PontuacaoServiceFalso _pontos = new();
        private readonly TarefaAdministracaoService _service;

        public PrioridadesTests()
        {
            _service = new(new TarefaAdministracaoRepositoryFalso(), _pontos);
        }
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        private static PrioridadeParcialDTO Patch(string json) =>
            JsonSerializer.Deserialize<PrioridadeParcialDTO>(json, Json)!;

        private Task<TarefaAdministracaoDTO> CriarTarefa() => _service.Criar(new NovaTarefaAdministracaoDTO
        {
            Nome = "Relatório de coleta",
            Observacao = "Enviar por e-mail",
            Prazo = "20/12/2026",
            Prioridade = PrioridadeTarefaAdministracao.Secundaria
        });

        [Fact]
        public async Task Lista_a_tarefa_do_admin_no_formato_do_quadro()
        {
            await CriarTarefa();

            var p = Assert.Single(await _service.ListarComoPrioridades());
            Assert.Equal("Relatório de coleta", p.Titulo);
            Assert.Equal("2026-12-20", p.Prazo);
            Assert.Equal("Enviar por e-mail", p.Observacao);
            Assert.Equal("secundario", p.Nivel);
            Assert.Equal("pendente", p.StatusEnvio);
            Assert.Null(p.EntregueVia);
        }

        [Fact]
        public async Task Mudancas_no_quadro_aparecem_na_tarefa_do_admin()
        {
            var t = await CriarTarefa();

            await _service.AlterarComoPrioridade(t.Id, Patch("{\"responsavel\":\"Kelvin\"}"), Perfis.AgenteTrafego, "Kelvin", 2);
            await _service.AlterarComoPrioridade(t.Id, Patch("{\"entregueVia\":\"email\"}"), Perfis.AgenteTrafego, "Kelvin", 2);
            var p = await _service.AlterarComoPrioridade(t.Id, Patch("{\"statusEnvio\":\"concluido\"}"), Perfis.AgenteTrafego, "Kelvin", 2);

            Assert.Equal("Kelvin", p.Responsavel);
            Assert.Equal("concluido", p.StatusEnvio);

            var tarefa = await _service.Obter(t.Id);
            Assert.Equal(StatusTarefaAdministracao.Concluidas, tarefa.Status);
            Assert.Equal(CanalEnvio.Email, tarefa.EnviadoVia);
            Assert.Equal("Kelvin", tarefa.FeitoPor);

            // Concluir rende os pontos de "tarefa do gestor" para quem concluiu.
            var (usuario, regra, chave) = Assert.Single(_pontos.Concedidos);
            Assert.Equal((2, "tarefa-gestor", $"tarefa-adm:{t.Id}"), (usuario, regra, chave));
        }

        [Fact]
        public async Task Recusa_concluir_sem_canal_e_status_invalido()
        {
            var t = await CriarTarefa();

            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AlterarComoPrioridade(t.Id, Patch("{\"statusEnvio\":\"concluido\"}"), Perfis.AgenteTrafego, "K", 2));
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AlterarComoPrioridade(t.Id, Patch("{\"statusEnvio\":\"feito\"}"), Perfis.AgenteTrafego, "K", 2));
        }
    }
}
