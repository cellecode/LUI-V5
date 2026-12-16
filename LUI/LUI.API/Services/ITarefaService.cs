using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface ITarefaService
    {
        Task<List<TarefaDTO>> Listar(string? status);
        Task<TarefaDTO> Obter(int id);
        Task<TarefaDTO> Criar(TarefaEntradaDTO dto);
        Task<TarefaDTO> Atualizar(int id, TarefaEntradaDTO dto);
        Task<TarefaDTO> MudarStatus(int id, string status);
        Task<TarefaDTO> Alterar(int id, TarefaParcialDTO dto, int usuarioId);
        Task Remover(int id);
    }
}
