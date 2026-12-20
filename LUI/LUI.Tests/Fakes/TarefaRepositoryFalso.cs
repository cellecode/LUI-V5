using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    // Repositorio em memoria para testar o TarefaService sem banco.
    public class TarefaRepositoryFalso : ITarefaRepository
    {
        public List<Tarefa> Itens { get; } = new();

        public Task<List<Tarefa>> Listar(string? status) =>
            Task.FromResult(Itens.Where(t => status == null || t.Status == status).ToList());

        public Task<Tarefa?> BuscarPorId(int id) =>
            Task.FromResult(Itens.FirstOrDefault(t => t.Id == id));

        public Task Adicionar(Tarefa tarefa)
        {
            tarefa.Id = Itens.Count + 1;
            Itens.Add(tarefa);
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;

        public Task Remover(Tarefa tarefa)
        {
            Itens.Remove(tarefa);
            return Task.CompletedTask;
        }
    }
}
