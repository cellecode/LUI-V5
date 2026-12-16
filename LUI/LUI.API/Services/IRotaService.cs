using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IRotaService
    {
        Task<List<RotaDTO>> Listar();
        Task<RotaDTO> Obter(int id);
        Task<RotaDTO> Criar(RotaEntradaDTO dto);
        Task<RotaDTO> Atualizar(int id, RotaEntradaDTO dto);
        Task Remover(int id);
        // Pontos de coleta da rota da jornada (pelo "Setor" da escala); lista vazia se nao houver rota.
        Task<List<PontoColetaDTO>> PontosDaRota(string rotaOuSetor);
    }
}
