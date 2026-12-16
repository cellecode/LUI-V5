using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class PontuacaoRepository : IPontuacaoRepository
    {
        private readonly AppDbContext _context;

        public PontuacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteChave(string chave) =>
            await _context.EventosPontos.AnyAsync(e => e.Chave == chave);

        public async Task Registrar(EventoPontos evento)
        {
            var usuario = await _context.Usuarios.FindAsync(evento.UsuarioId);
            if (usuario == null) return;

            usuario.Xp += evento.Pontos;
            await _context.EventosPontos.AddAsync(evento);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EventoPontos>> ListarDoSetor(string setor, DateTime desdeUtc, DateTime ateUtc) =>
            await _context.EventosPontos.AsNoTracking()
                .Where(e => e.Setor == setor && e.Em >= desdeUtc && e.Em < ateUtc)
                .OrderBy(e => e.Em).ThenBy(e => e.Id)
                .ToListAsync();

        public async Task<List<EventoPontos>> ListarDoUsuario(int usuarioId) =>
            await _context.EventosPontos.AsNoTracking()
                .Where(e => e.UsuarioId == usuarioId)
                .OrderBy(e => e.Em)
                .ToListAsync();

        public async Task<List<Usuario>> ListarParticipantes(string perfil) =>
            await _context.Usuarios.AsNoTracking()
                .Where(u => u.Perfil == perfil && u.Ativo)
                .ToListAsync();
    }
}
