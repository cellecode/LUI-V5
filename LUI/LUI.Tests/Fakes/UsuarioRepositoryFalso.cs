using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class UsuarioRepositoryFalso : IUsuarioRepository
    {
        public List<Usuario> Itens { get; } = new();

        public Task<Usuario?> BuscarPorId(int id) => Task.FromResult(Itens.FirstOrDefault(u => u.Id == id));
        public Task<Usuario?> BuscarPorMatricula(string matricula) =>
            Task.FromResult(Itens.FirstOrDefault(u => u.Matricula == matricula));
        public Task<List<Usuario>> ListarFuncionarios() => Task.FromResult(Itens.ToList());
        public Task<bool> ExisteMatricula(string matricula, int? ignorarId = null) =>
            Task.FromResult(Itens.Any(u => u.Matricula == matricula && u.Id != ignorarId));
        public Task<bool> ExisteCpf(string cpf, int? ignorarId = null) =>
            Task.FromResult(Itens.Any(u => u.Cpf == cpf && u.Id != ignorarId));
        public Task Adicionar(Usuario usuario) { Itens.Add(usuario); return Task.CompletedTask; }
        public Task Salvar() => Task.CompletedTask;
        public Task<List<Usuario>> ListarMotoristasAtivos() =>
            Task.FromResult(Itens.Where(u => u.Perfil == Perfis.Motorista && u.Ativo).OrderBy(u => u.Nome).ToList());
        public Task<List<Usuario>> BuscarPorIds(IEnumerable<int> ids) =>
            Task.FromResult(Itens.Where(u => ids.Contains(u.Id)).ToList());
    }
}
