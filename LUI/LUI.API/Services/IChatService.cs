using LUI.API.DTOs;

namespace LUI.API.Services
{
    // Chat entre cada motorista e o setor de trafego (conversa compartilhada pela equipe).
    public interface IChatService
    {
        // ---- trafego ----
        Task<List<ConversaDTO>> ListarConversas();
        Task<ConversaDTO> AbrirConversa(AbrirConversaDTO dto);
        Task<List<MensagemDTO>> MensagensDaConversa(string conversaId);
        Task<MensagemDTO> EnviarDoTrafego(string conversaId, int agenteId, string texto);
        Task MarcarLidaTrafego(string conversaId);

        // ---- motorista ----
        Task<List<MensagemDTO>> MinhasMensagens(int motoristaId);
        Task<MensagemDTO> EnviarDoMotorista(int motoristaId, string texto);
    }
}
