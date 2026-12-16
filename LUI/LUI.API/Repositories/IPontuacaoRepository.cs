using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IPontuacaoRepository
    {
        Task<bool> ExisteChave(string chave);
        // Grava o evento e soma os pontos no XP do usuario, juntos.
        Task Registrar(EventoPontos evento);
        Task<List<EventoPontos>> ListarDoSetor(string setor, DateTime desdeUtc, DateTime ateUtc);
        Task<List<EventoPontos>> ListarDoUsuario(int usuarioId);
        Task<List<Usuario>> ListarParticipantes(string perfil);
    }
}
