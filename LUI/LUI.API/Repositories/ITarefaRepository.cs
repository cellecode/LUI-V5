using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface ITarefaRepository
    {
        Task<List<Tarefa>> Listar(string? status);
        Task<Tarefa?> BuscarPorId(int id);
        Task Adicionar(Tarefa tarefa);
        Task Salvar();
        Task Remover(Tarefa tarefa);
    }
}
