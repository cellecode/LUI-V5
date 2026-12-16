using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IRotaRepository
    {
        Task<List<Rota>> Listar();
        Task<Rota?> BuscarPorId(int id);
        Task<bool> ExisteNome(string nome, int? ignorarId = null);
        Task Adicionar(Rota rota);
        Task Salvar();
        Task Remover(Rota rota);
    }
}
