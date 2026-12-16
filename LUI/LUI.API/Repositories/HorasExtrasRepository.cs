using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class HorasExtrasRepository : IHorasExtrasRepository
    {
        private readonly AppDbContext _context;

        public HorasExtrasRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RegistroHorasExtrasMensal>> Listar() =>
            await _context.RegistrosHorasExtras
                .AsNoTracking()
                .Include(r => r.Setores)
                .OrderBy(r => r.Mes)
                .ToListAsync();

        // Include traz as linhas de setor junto, numa so consulta.
        public async Task<RegistroHorasExtrasMensal?> BuscarPorMes(string mes) =>
            await _context.RegistrosHorasExtras
                .Include(r => r.Setores)
                .FirstOrDefaultAsync(r => r.Mes == mes);

        public async Task Adicionar(RegistroHorasExtrasMensal registro)
        {
            await _context.RegistrosHorasExtras.AddAsync(registro);
            await _context.SaveChangesAsync();
        }

        public async Task SubstituirSetores(RegistroHorasExtrasMensal registro, IEnumerable<HoraExtraSetor> novosSetores)
        {
            // Tudo vai no mesmo SaveChangesAsync: ou troca tudo, ou nao troca nada.
            _context.HorasExtrasSetor.RemoveRange(registro.Setores);
            registro.Setores = novosSetores.ToList();
            registro.AtualizadoEm = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task Remover(RegistroHorasExtrasMensal registro)
        {
            _context.RegistrosHorasExtras.Remove(registro);
            await _context.SaveChangesAsync();
        }
    }
}
