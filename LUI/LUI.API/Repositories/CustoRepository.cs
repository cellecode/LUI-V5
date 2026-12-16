using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class CustoRepository : ICustoRepository
    {
        private readonly AppDbContext _context;

        public CustoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RegistroCustoMensal>> Listar() =>
            await _context.RegistrosCusto.AsNoTracking().OrderBy(r => r.Mes).ToListAsync();

        public async Task<RegistroCustoMensal?> BuscarPorMes(string mes) =>
            await _context.RegistrosCusto.FindAsync(mes);

        public async Task Adicionar(RegistroCustoMensal registro)
        {
            await _context.RegistrosCusto.AddAsync(registro);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task Remover(RegistroCustoMensal registro)
        {
            _context.RegistrosCusto.Remove(registro);
            await _context.SaveChangesAsync();
        }
    }
}
