using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface ICustoRepository
    {
        Task<List<RegistroCustoMensal>> Listar();
        Task<RegistroCustoMensal?> BuscarPorMes(string mes);
        Task Adicionar(RegistroCustoMensal registro);
        Task Salvar();
        Task Remover(RegistroCustoMensal registro);
    }
}
