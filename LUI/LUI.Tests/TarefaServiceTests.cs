using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class TarefaServiceTests
    {
        private readonly TarefaRepositoryFalso _repositorio = new();
        private readonly TarefaService _service;

        public TarefaServiceTests()
        {
            _service = new TarefaService(_repositorio, new PontuacaoServiceFalso());
        }

        private Tarefa Nova(string status)
        {
            var tarefa = new Tarefa { Id = _repositorio.Itens.Count + 1, Titulo = "Varrer praça", Responsavel = "Equipe A", Status = status };
            _repositorio.Itens.Add(tarefa);
            return tarefa;
        }

        [Theory]
        [InlineData(StatusTarefa.Pendente)]
        [InlineData(StatusTarefa.Progresso)]
        public async Task Tarefa_concluida_nao_muda_de_status(string novo)
        {
            var tarefa = Nova(StatusTarefa.Concluido);

            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Alterar(tarefa.Id, new TarefaParcialDTO { Status = novo }, usuarioId: 1));
            await Assert.ThrowsAsync<RegraNegocioException>(() => _service.MudarStatus(tarefa.Id, novo));
            Assert.Equal(StatusTarefa.Concluido, tarefa.Status);
        }

        [Fact]
        public async Task Tarefa_aberta_pode_ser_concluida()
        {
            var tarefa = Nova(StatusTarefa.Progresso);

            var salva = await _service.Alterar(tarefa.Id, new TarefaParcialDTO { Status = StatusTarefa.Concluido }, usuarioId: 1);

            Assert.Equal(StatusTarefa.Concluido, salva.Status);
        }

        [Fact]
        public async Task Tarefa_concluida_ainda_pode_ter_o_titulo_editado()
        {
            var tarefa = Nova(StatusTarefa.Concluido);

            var salva = await _service.Alterar(tarefa.Id, new TarefaParcialDTO { Titulo = "Varrer praça central" }, usuarioId: 1);

            Assert.Equal("Varrer praça central", salva.Titulo);
            Assert.Equal(StatusTarefa.Concluido, salva.Status);
        }
    }
}
