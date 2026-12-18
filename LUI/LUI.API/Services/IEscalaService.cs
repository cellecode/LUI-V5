using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IEscalaService
    {
        Task<List<EscalaDTO>> Listar(string perfil);
        Task<EscalaDTO> Obter(int id, string perfil);
        Task<EscalaDTO> Criar(EscalaEntradaDTO dto);
        Task<EscalaDTO> Atualizar(int id, EscalaEntradaDTO dto);
        Task Remover(int id);
        Task<List<CondutorDTO>> ListarCondutores();
    }
}
