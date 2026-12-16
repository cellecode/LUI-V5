using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class PontuacaoRepositoryFalso : IPontuacaoRepository
    {
        public List<EventoPontos> Eventos { get; } = new();
        public List<Usuario> Usuarios { get; } = new();

        public Task<bool> ExisteChave(string chave) => Task.FromResult(Eventos.Any(e => e.Chave == chave));

        public Task Registrar(EventoPontos evento)
        {
            var u = Usuarios.FirstOrDefault(x => x.Id == evento.UsuarioId);
            if (u == null) return Task.CompletedTask;
            u.Xp += evento.Pontos;
            evento.Id = Eventos.Count + 1;
            Eventos.Add(evento);
            return Task.CompletedTask;
        }

        public Task<List<EventoPontos>> ListarDoSetor(string setor, DateTime desdeUtc, DateTime ateUtc) =>
            Task.FromResult(Eventos.Where(e => e.Setor == setor && e.Em >= desdeUtc && e.Em < ateUtc).ToList());

        public Task<List<EventoPontos>> ListarDoUsuario(int usuarioId) =>
            Task.FromResult(Eventos.Where(e => e.UsuarioId == usuarioId).ToList());

        public Task<List<Usuario>> ListarParticipantes(string perfil) =>
            Task.FromResult(Usuarios.Where(u => u.Perfil == perfil && u.Ativo).ToList());
    }
}
