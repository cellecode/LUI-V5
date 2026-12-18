using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IAlertaService
    {
        // Trafego: todos os alertas (atraso e acidente)
        Task<List<NotificacaoDTO>> Notificacoes();
        Task MarcarLida(int id);
        Task MarcarTodasLidas();

        // Administracao: so acidentes
        Task<List<AcidenteDTO>> Acidentes();
        Task<AcidenteDTO> DefinirCiencia(int id, bool ciente);
    }
}
