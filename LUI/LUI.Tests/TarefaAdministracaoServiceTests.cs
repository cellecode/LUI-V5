using System.Text.Json;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class TarefaAdministracaoServiceTests
    {
        private readonly TarefaAdministracaoRepositoryFalso _repositorio = new();
        private readonly TarefaAdministracaoService _service;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public TarefaAdministracaoServiceTests()
        {
            _service = new TarefaAdministracaoService(_repositorio, new PontuacaoServiceFalso());
        }

        private Task<TarefaAdministracaoDTO> CriarTarefa() => _service.Criar(new NovaTarefaAdministracaoDTO
        {
            Nome = "Enviar relatório",
            Prazo = "20/12/2026",
            Observacao = "",
            Prioridade = PrioridadeTarefaAdministracao.Urgente
        });

        private static TarefaAdministracaoParcialDTO Patch(string json) =>
            JsonSerializer.Deserialize<TarefaAdministracaoParcialDTO>(json, Json)!;

        [Fact]
        public async Task Criar_nasce_em_solicitadas_com_prazo_no_formato_do_front()
        {
            var criada = await CriarTarefa();

            Assert.Equal(StatusTarefaAdministracao.Solicitadas, criada.Status);
            Assert.Equal("20/12/2026", criada.Prazo);
            Assert.Equal("", criada.AtualizadaEm);
        }

        [Fact]
        public async Task Criar_recusa_prazo_invalido()
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() => _service.Criar(new NovaTarefaAdministracaoDTO
            {
                Nome = "X",
                Prazo = "31/02/2026",
                Prioridade = PrioridadeTarefaAdministracao.Urgente
            }));
        }

        [Fact]
        public async Task Trafego_muda_status_e_registra_quem_fez()
        {
            var t = await CriarTarefa();

            var r = await _service.Alterar(t.Id, Patch("{\"status\":\"Em andamento\"}"), Perfis.AgenteTrafego, "Maria", 2);

            Assert.Equal(StatusTarefaAdministracao.EmAndamento, r.Status);
            Assert.Equal("Maria", r.FeitoPor);
            Assert.NotEqual("", r.AtualizadaEm);
        }

        [Fact]
        public async Task Concluir_exige_canal_de_envio()
        {
            var t = await CriarTarefa();

            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Alterar(t.Id, Patch("{\"status\":\"Concluídas\"}"), Perfis.AgenteTrafego, "Maria", 2));

            await _service.Alterar(t.Id, Patch("{\"enviadoVia\":\"whatsapp\"}"), Perfis.AgenteTrafego, "Maria", 2);
            var r = await _service.Alterar(t.Id, Patch("{\"status\":\"Concluídas\"}"), Perfis.AgenteTrafego, "Maria", 2);

            Assert.Equal(StatusTarefaAdministracao.Concluidas, r.Status);
            Assert.Equal(CanalEnvio.Whatsapp, r.EnviadoVia);
        }

        [Fact]
        public async Task EnviadoVia_null_limpa_e_campo_ausente_nao_mexe()
        {
            var t = await CriarTarefa();
            await _service.Alterar(t.Id, Patch("{\"enviadoVia\":\"email\"}"), Perfis.AgenteTrafego, "Maria", 2);

            var semCampo = await _service.Alterar(t.Id, Patch("{\"status\":\"Em andamento\"}"), Perfis.AgenteTrafego, "Maria", 2);
            Assert.Equal(CanalEnvio.Email, semCampo.EnviadoVia);

            var limpo = await _service.Alterar(t.Id, Patch("{\"enviadoVia\":null}"), Perfis.AgenteTrafego, "Maria", 2);
            Assert.Null(limpo.EnviadoVia);
        }

        [Fact]
        public async Task Trafego_nao_muda_prioridade_e_administrador_nao_muda_andamento()
        {
            var t = await CriarTarefa();

            await Assert.ThrowsAsync<AcessoNegadoException>(() =>
                _service.Alterar(t.Id, Patch("{\"prioridade\":\"Imediata\"}"), Perfis.AgenteTrafego, "Maria", 2));
            await Assert.ThrowsAsync<AcessoNegadoException>(() =>
                _service.Alterar(t.Id, Patch("{\"enviadoVia\":\"email\"}"), Perfis.Administrador, "Admin", 2));
        }
    }
}
