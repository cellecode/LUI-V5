using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class RotaRepository : IRotaRepository
    {
        private readonly AppDbContext _context;

        public RotaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Rota>> Listar() =>
            await _context.Rotas.AsNoTracking().Include(r => r.Pontos).OrderBy(r => r.Nome).ToListAsync();

        public async Task<Rota?> BuscarPorId(int id) =>
            await _context.Rotas.Include(r => r.Pontos).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<bool> ExisteNome(string nome, int? ignorarId = null) =>
            await _context.Rotas.AnyAsync(r => r.Nome.ToLower() == nome.ToLower() && r.Id != ignorarId);

        public async Task Adicionar(Rota rota)
        {
            await _context.Rotas.AddAsync(rota);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task Remover(Rota rota)
        {
            _context.Rotas.Remove(rota);
            await _context.SaveChangesAsync();
        }
    }
}
