using LUI.API.DTOs;
using LUI.API.Services;

namespace LUI.Tests.Fakes
{
    // Guarda os pontos concedidos, para os testes conferirem.
    public class PontuacaoServiceFalso : IPontuacaoService
    {
        public List<(int UsuarioId, string Regra, string Chave)> Concedidos { get; } = new();

        public Task Conceder(int usuarioId, string regra, string chave)
        {
            Concedidos.Add((usuarioId, regra, chave));
            return Task.CompletedTask;
        }

        public Task<EstatisticasDTO> Estatisticas(int usuarioId, string perfil) => Task.FromResult(new EstatisticasDTO());
        public Task<RankingMesDTO> Ranking(string setor, int usuarioId, string perfil) => Task.FromResult(new RankingMesDTO());
    }
}
