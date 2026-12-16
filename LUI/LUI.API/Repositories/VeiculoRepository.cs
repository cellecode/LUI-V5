using LUI.API.Data;
using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Repositories
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly AppDbContext _context;

        public VeiculoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<VeiculoManutencao>> Listar(string? busca, string? gravidade, string? status)
        {
            var consulta = _context.Veiculos.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = busca.Trim();
                consulta = consulta.Where(v => v.Placa.Contains(termo)
                                            || v.Equipamento.Contains(termo)
                                            || v.Defeito.Contains(termo));
            }
            if (!string.IsNullOrWhiteSpace(gravidade)) consulta = consulta.Where(v => v.Gravidade == gravidade);
            if (!string.IsNullOrWhiteSpace(status)) consulta = consulta.Where(v => v.Status == status);

            return await consulta.OrderByDescending(v => v.RegistradoEm).ThenByDescending(v => v.Id).ToListAsync();
        }

        public async Task<VeiculoManutencao?> BuscarPorId(int id) =>
            await _context.Veiculos.FindAsync(id);

        public async Task<bool> ExisteOcorrenciaAberta(string placa, int? ignorarId = null) =>
            await _context.Veiculos.AnyAsync(v => v.Placa == placa
                                               && v.Status != StatusManutencao.Resolvido
                                               && v.Id != ignorarId);

        public async Task Adicionar(VeiculoManutencao veiculo)
        {
            await _context.Veiculos.AddAsync(veiculo);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();

        public async Task Remover(VeiculoManutencao veiculo)
        {
            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();
        }
    }
}
