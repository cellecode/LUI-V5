using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IPontuacaoService
    {
        // Da os pontos da regra ao usuario. A mesma chave so pontua uma vez.
        Task Conceder(int usuarioId, string regra, string chave);
        Task<EstatisticasDTO> Estatisticas(int usuarioId, string perfil);
        Task<RankingMesDTO> Ranking(string setor, int usuarioId, string perfil);
    }
}
