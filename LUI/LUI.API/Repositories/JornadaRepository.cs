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

        public async Task<List<Viagem>> ListarRequerimentos() =>
            await _context.Viagens.AsNoTracking()
                .Where(v => v.RequerimentoJson != null || v.ChecklistJson.Contains("\"nao-conforme\""))
                .OrderByDescending(v => v.Fim)
                .Select(v => new Viagem
                {
                    Id = v.Id,
                    OperacaoId = v.OperacaoId,
                    UsuarioId = v.UsuarioId,
                    Motorista = v.Motorista,
                    MatriculaMotorista = v.MatriculaMotorista,
                    Placa = v.Placa,
                    TipoVeiculo = v.TipoVeiculo,
                    Local = v.Local,
                    Rota = v.Rota,
                    Inicio = v.Inicio,
                    Fim = v.Fim,
                    DistanciaKm = v.DistanciaKm,
                    PesoColetadoKg = v.PesoColetadoKg,
                    Observacoes = v.Observacoes,
                    ChecklistEnviadoEm = v.ChecklistEnviadoEm,
                    PontosRanking = v.PontosRanking,
                    ComprovanteBafometro = v.ComprovanteBafometro,
                    ChecklistJson = v.ChecklistJson,
                    ObservacoesChecklistJson = v.ObservacoesChecklistJson,
                    RequerimentoJson = v.RequerimentoJson,
                    AgentesJson = v.AgentesJson,
                    FotosJson = "[]",
                    GanhosJson = v.GanhosJson
                })
                .ToListAsync();

        public async Task<List<Viagem>> ResumoViagens() =>
            await _context.Viagens.AsNoTracking()
                .Select(v => new Viagem
                {
                    Id = v.Id,
                    Placa = v.Placa,
                    Inicio = v.Inicio,
                    Fim = v.Fim,
                    PesoColetadoKg = v.PesoColetadoKg
                })
                .ToListAsync();

        public async Task AdicionarViagem(Viagem viagem)
        {
            await _context.Viagens.AddAsync(viagem);
            await _context.SaveChangesAsync();
        }

        public async Task Salvar() => await _context.SaveChangesAsync();
    }
}
