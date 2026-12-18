using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IChatRepository
    {
        Task<List<ConversaChat>> ListarConversas();
        Task<ConversaChat?> BuscarConversa(int motoristaId);
        // Mensagens do motorista ainda nao lidas pelo trafego, por conversa.
        Task<Dictionary<int, int>> NaoLidasTrafego();
        // As ultimas mensagens da conversa, da mais antiga para a mais nova.
        Task<List<MensagemChat>> Mensagens(int motoristaId, int limite);
        // Grava a mensagem e atualiza (ou cria) a conversa juntas.
        Task AdicionarMensagem(ConversaChat conversa, bool conversaNova, MensagemChat mensagem);
        Task Salvar();
    }
}
