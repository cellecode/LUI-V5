using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class EmpresaRepositoryFalso : IEmpresaRepository
    {
        public Empresa? Registro { get; private set; }

        public Task<Empresa?> Obter() => Task.FromResult(Registro);

        public Task Adicionar(Empresa empresa)
        {
            empresa.Id = 1;
            Registro = empresa;
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;
    }
}
