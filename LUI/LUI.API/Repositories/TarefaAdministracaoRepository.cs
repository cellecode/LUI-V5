using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class TarefaAdministracaoRepository : ITarefaAdministracaoRepository
    {
        private readonly AppDbContext _context;

        public TarefaAdministracaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TarefaAdministracao>> Listar() =>
            await _context.TarefasAdministracao.AsNoTracking()
                .OrderBy(t => t.Prazo).ThenBy(t => t.Id).ToListAsync();

        public async Task<TarefaAdministracao?> BuscarPorId(int id) =>
            await _context.TarefasAdministracao.FindAsync(id);

        public async Task Adicionar(TarefaAdministracao tarefa)
        {
            await _context.TarefasAdministracao.AddAsync(tarefa);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();
    }
}
