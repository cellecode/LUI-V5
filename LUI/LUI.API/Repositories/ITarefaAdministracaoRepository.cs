using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface ITarefaAdministracaoRepository
    {
        Task<List<TarefaAdministracao>> Listar();
        Task<TarefaAdministracao?> BuscarPorId(int id);
        Task Adicionar(TarefaAdministracao tarefa);
        Task Salvar();
    }
}
