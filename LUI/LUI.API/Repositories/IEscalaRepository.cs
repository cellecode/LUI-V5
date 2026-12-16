using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IEscalaRepository
    {
        Task<List<Escala>> Listar(bool somentePublicadas);
        Task<Escala?> BuscarPorId(int id);
        Task Adicionar(Escala escala);
        Task Salvar();
        Task Remover(Escala escala);
    }
}
