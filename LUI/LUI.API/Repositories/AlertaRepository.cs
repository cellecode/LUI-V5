using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class AlertaRepository : IAlertaRepository
    {
        private readonly AppDbContext _context;

        public AlertaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Adicionar(AlertaMotorista alerta)
        {
            await _context.AlertasMotorista.AddAsync(alerta);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AlertaMotorista>> Listar(string? tipo, int limite)
        {
            var consulta = _context.AlertasMotorista.AsNoTracking().AsQueryable();
            if (tipo != null) consulta = consulta.Where(a => a.Tipo == tipo);
            return await consulta.OrderByDescending(a => a.CriadoEm).ThenByDescending(a => a.Id).Take(limite).ToListAsync();
        }

        public async Task<AlertaMotorista?> BuscarPorId(int id) =>
            await _context.AlertasMotorista.FindAsync(id);

        public async Task<AlertaMotorista?> UltimoDaOperacao(string operacaoId, string tipo) =>
            await _context.AlertasMotorista.AsNoTracking()
                .Where(a => a.OperacaoId == operacaoId && a.Tipo == tipo)
                .OrderByDescending(a => a.CriadoEm)
                .FirstOrDefaultAsync();

        public async Task MarcarTodasLidasTrafego() =>
            await _context.AlertasMotorista.Where(a => !a.LidaTrafego)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.LidaTrafego, true));

        public async Task Salvar() => await _context.SaveChangesAsync();
    }
}
