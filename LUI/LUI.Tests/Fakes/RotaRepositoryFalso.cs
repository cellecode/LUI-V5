using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class RotaRepositoryFalso : IRotaRepository
    {
        public List<Rota> Itens { get; } = new();

        public Task<List<Rota>> Listar() => Task.FromResult(Itens.OrderBy(r => r.Nome).ToList());
        public Task<Rota?> BuscarPorId(int id) => Task.FromResult(Itens.FirstOrDefault(r => r.Id == id));
        public Task<bool> ExisteNome(string nome, int? ignorarId = null) =>
            Task.FromResult(Itens.Any(r => r.Nome == nome && r.Id != ignorarId));
        public Task Adicionar(Rota rota) { rota.Id = Itens.Count + 1; Itens.Add(rota); return Task.CompletedTask; }
        public Task Salvar() => Task.CompletedTask;
        public Task Remover(Rota rota) { Itens.Remove(rota); return Task.CompletedTask; }
    }
}
