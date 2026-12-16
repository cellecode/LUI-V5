using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IEmpresaRepository
    {
        Task<Empresa?> Obter();
        Task Adicionar(Empresa empresa);
        Task Salvar();
    }
}
