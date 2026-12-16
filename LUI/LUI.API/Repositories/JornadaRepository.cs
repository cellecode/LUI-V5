using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class JornadaRepository : IJornadaRepository
    {
        private readonly AppDbContext _context;

        public JornadaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Operacao?> BuscarOperacao(string id) =>
            await _context.Operacoes.FindAsync(id);

        public async Task<Operacao?> OperacaoAberta(int usuarioId) =>
            await _context.Operacoes
                .Where(o => o.UsuarioId == usuarioId && o.Status != StatusOperacao.Concluido)
                .OrderByDescending(o => o.IniciadaEm)
                .FirstOrDefaultAsync();

        public async Task<List<Operacao>> ListarOperacoes(DateTime concluidasDesdeUtc) =>
            await _context.Operacoes.AsNoTracking()
                .Where(o => o.Status != StatusOperacao.Concluido || o.FinalizadaEm >= concluidasDesdeUtc)
                .OrderBy(o => o.Horario).ThenBy(o => o.IniciadaEm)
                .ToListAsync();

        public async Task AdicionarOperacao(Operacao operacao)
        {
            await _context.Operacoes.AddAsync(operacao);
            await _context.SaveChangesAsync();
        }

        public async Task<Viagem?> BuscarViagem(string id) =>
            await _context.Viagens.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

        public async Task<Viagem?> ViagemDaOperacao(string operacaoId) =>
            await _context.Viagens.AsNoTracking().FirstOrDefaultAsync(v => v.OperacaoId == operacaoId);

        public async Task<List<Viagem>> ListarViagens(int? usuarioId)
        {
            var consulta = _context.Viagens.AsNoTracking().AsQueryable();
            if (usuarioId != null) consulta = consulta.Where(v => v.UsuarioId == usuarioId);
            return await consulta.OrderByDescending(v => v.Fim).ToListAsync();
        }

        public async Task AdicionarViagem(Viagem viagem)
        {
            await _context.Viagens.AddAsync(viagem);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();
    }
}
