using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IFrotaService
    {
        Task<List<VeiculoDTO>> Listar(string? busca, string? gravidade, string? status);
        Task<VeiculoDTO> Obter(int id);
        Task<VeiculoDTO> Registrar(VeiculoEntradaDTO dto);
        Task<VeiculoDTO> Atualizar(int id, VeiculoEntradaDTO dto);
        Task<VeiculoDTO> MudarStatus(int id, string status);
        Task<VeiculoDTO> Alterar(int id, VeiculoParcialDTO dto);
        Task Remover(int id);
    }
}
