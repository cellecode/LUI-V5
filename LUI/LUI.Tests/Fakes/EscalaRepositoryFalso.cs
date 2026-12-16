using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class EscalaRepositoryFalso : IEscalaRepository
    {
        public List<Escala> Itens { get; } = new();

        public Task<List<Escala>> Listar(bool somentePublicadas) =>
            Task.FromResult(Itens.Where(e => !somentePublicadas || e.Status == StatusEscala.Publicada).ToList());

        public Task<Escala?> BuscarPorId(int id) => Task.FromResult(Itens.FirstOrDefault(e => e.Id == id));

        public Task Adicionar(Escala escala)
        {
            escala.Id = Itens.Count + 1;
            Itens.Add(escala);
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;

        public Task Remover(Escala escala) { Itens.Remove(escala); return Task.CompletedTask; }
    }
}
