using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ConversaChat>> ListarConversas() =>
            await _context.ConversasChat.AsNoTracking().ToListAsync();

        public async Task<ConversaChat?> BuscarConversa(int motoristaId) =>
            await _context.ConversasChat.FindAsync(motoristaId);

        public async Task<Dictionary<int, int>> NaoLidasTrafego() =>
            await (from m in _context.MensagensChat
                   join c in _context.ConversasChat on m.MotoristaId equals c.MotoristaId
                   where m.Autor == AutorChat.Motorista && (c.LidaTrafegoEm == null || m.EnviadaEm > c.LidaTrafegoEm)
                   group m by m.MotoristaId into g
                   select new { g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Total);

        public async Task<List<MensagemChat>> Mensagens(int motoristaId, int limite)
        {
            var ultimas = await _context.MensagensChat.AsNoTracking()
                .Where(m => m.MotoristaId == motoristaId)
                .OrderByDescending(m => m.EnviadaEm).ThenByDescending(m => m.Id)
                .Take(limite)
                .ToListAsync();
            ultimas.Reverse();
            return ultimas;
        }

        public async Task AdicionarMensagem(ConversaChat conversa, bool conversaNova, MensagemChat mensagem)
        {
            if (conversaNova) await _context.ConversasChat.AddAsync(conversa);
            await _context.MensagensChat.AddAsync(mensagem);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();
    }
}
