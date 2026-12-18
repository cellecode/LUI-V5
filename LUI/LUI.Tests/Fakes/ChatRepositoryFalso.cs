using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class ChatRepositoryFalso : IChatRepository
    {
        public List<ConversaChat> Conversas { get; } = new();
        public List<MensagemChat> Itens { get; } = new();
        private int _proximoId = 1;

        public Task<List<ConversaChat>> ListarConversas() => Task.FromResult(Conversas.ToList());
        public Task<ConversaChat?> BuscarConversa(int motoristaId) =>
            Task.FromResult(Conversas.FirstOrDefault(c => c.MotoristaId == motoristaId));
        public Task<Dictionary<int, int>> NaoLidasTrafego() =>
            Task.FromResult(Itens
                .Where(m => m.Autor == AutorChat.Motorista)
                .Where(m => Conversas.First(c => c.MotoristaId == m.MotoristaId) is var c && (c.LidaTrafegoEm == null || m.EnviadaEm > c.LidaTrafegoEm))
                .GroupBy(m => m.MotoristaId).ToDictionary(g => g.Key, g => g.Count()));
        public Task<List<MensagemChat>> Mensagens(int motoristaId, int limite) =>
            Task.FromResult(Itens.Where(m => m.MotoristaId == motoristaId).OrderBy(m => m.EnviadaEm).ThenBy(m => m.Id).TakeLast(limite).ToList());
        public Task AdicionarMensagem(ConversaChat conversa, bool conversaNova, MensagemChat mensagem)
        {
            if (conversaNova) Conversas.Add(conversa);
            mensagem.Id = _proximoId++;
            Itens.Add(mensagem);
            return Task.CompletedTask;
        }
        public Task Salvar() => Task.CompletedTask;
    }
}
