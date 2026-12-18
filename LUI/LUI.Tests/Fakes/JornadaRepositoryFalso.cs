using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class JornadaRepositoryFalso : IJornadaRepository
    {
        public List<Operacao> Operacoes { get; } = new();
        public List<Viagem> Viagens { get; } = new();

        public Task<Operacao?> BuscarOperacao(string id) => Task.FromResult(Operacoes.FirstOrDefault(o => o.Id == id));
        public Task<Operacao?> OperacaoAberta(int usuarioId) =>
            Task.FromResult(Operacoes.FirstOrDefault(o => o.UsuarioId == usuarioId && o.Status != StatusOperacao.Concluido));
        public Task<List<Operacao>> ListarOperacoes(DateTime concluidasDesdeUtc) =>
            Task.FromResult(Operacoes.Where(o => o.Status != StatusOperacao.Concluido || o.FinalizadaEm >= concluidasDesdeUtc).ToList());
        public Task AdicionarOperacao(Operacao operacao) { Operacoes.Add(operacao); return Task.CompletedTask; }
        public Task<Viagem?> BuscarViagem(string id) => Task.FromResult(Viagens.FirstOrDefault(v => v.Id == id));
        public Task<Viagem?> ViagemDaOperacao(string operacaoId) => Task.FromResult(Viagens.FirstOrDefault(v => v.OperacaoId == operacaoId));
        public Task<List<Viagem>> ListarViagens(int? usuarioId) =>
            Task.FromResult(Viagens.Where(v => usuarioId == null || v.UsuarioId == usuarioId).ToList());
        public Task<List<Viagem>> ListarRequerimentos() =>
            Task.FromResult(Viagens.Where(v => v.RequerimentoJson != null || v.ChecklistJson.Contains("\"nao-conforme\""))
                .OrderByDescending(v => v.Fim).ToList());
        public Task<List<Viagem>> ResumoViagens() => Task.FromResult(Viagens.ToList());
        public Task AdicionarViagem(Viagem viagem) { Viagens.Add(viagem); return Task.CompletedTask; }
        public Task Salvar() => Task.CompletedTask;
    }
}
