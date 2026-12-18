using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class EscalaRepository : IEscalaRepository
    {
        private readonly AppDbContext _context;

        public EscalaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Escala>> Listar(bool somentePublicadas)
        {
            var consulta = _context.Escalas.AsNoTracking()
                .Include(e => e.Linhas).ThenInclude(l => l.CondutorUsuario)
                .AsQueryable();

            if (somentePublicadas) consulta = consulta.Where(e => e.Status == StatusEscala.Publicada);

            return await consulta.OrderByDescending(e => e.Data).ThenBy(e => e.Id).ToListAsync();
        }

        public async Task<Escala?> BuscarPorId(int id) =>
            await _context.Escalas
                .Include(e => e.Linhas).ThenInclude(l => l.CondutorUsuario)
                .FirstOrDefaultAsync(e => e.Id == id);

        public async Task Adicionar(Escala escala)
        {
            await _context.Escalas.AddAsync(escala);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task Remover(Escala escala)
        {
            _context.Escalas.Remove(escala);
            await _context.SaveChangesAsync();
        }
    }
}
