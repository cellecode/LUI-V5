using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    // Repositorio em memoria para testar o TarefaAdministracaoService sem banco.
    public class TarefaAdministracaoRepositoryFalso : ITarefaAdministracaoRepository
    {
        public List<TarefaAdministracao> Itens { get; } = new();

        public Task<List<TarefaAdministracao>> Listar() => Task.FromResult(Itens.ToList());

        public Task<TarefaAdministracao?> BuscarPorId(int id) =>
            Task.FromResult(Itens.FirstOrDefault(t => t.Id == id));

        public Task Adicionar(TarefaAdministracao tarefa)
        {
            tarefa.Id = Itens.Count + 1;
            Itens.Add(tarefa);
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;
    }
}
