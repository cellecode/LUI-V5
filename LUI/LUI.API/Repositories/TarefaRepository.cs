using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly AppDbContext _context;

        public TarefaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tarefa>> Listar(string? status)
        {
            var consulta = _context.Tarefas.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(status)) consulta = consulta.Where(t => t.Status == status);

            return await consulta.OrderBy(t => t.Prazo).ThenBy(t => t.Id).ToListAsync();
        }

        public async Task<Tarefa?> BuscarPorId(int id) =>
            await _context.Tarefas.FindAsync(id);

        public async Task Adicionar(Tarefa tarefa)
        {
            await _context.Tarefas.AddAsync(tarefa);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task Remover(Tarefa tarefa)
        {
            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
        }
    }
}
