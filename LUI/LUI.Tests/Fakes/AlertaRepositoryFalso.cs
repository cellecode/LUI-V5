using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    public class AlertaRepositoryFalso : IAlertaRepository
    {
        public List<AlertaMotorista> Itens { get; } = new();

        public Task Adicionar(AlertaMotorista alerta)
        {
            alerta.Id = Itens.Count + 1;
            Itens.Add(alerta);
            return Task.CompletedTask;
        }

        public Task<List<AlertaMotorista>> Listar(string? tipo, int limite) =>
            Task.FromResult(Itens.Where(a => tipo == null || a.Tipo == tipo)
                .OrderByDescending(a => a.CriadoEm).ThenByDescending(a => a.Id).Take(limite).ToList());

        public Task<AlertaMotorista?> BuscarPorId(int id) => Task.FromResult(Itens.FirstOrDefault(a => a.Id == id));

        public Task<AlertaMotorista?> UltimoDaOperacao(string operacaoId, string tipo) =>
            Task.FromResult(Itens.Where(a => a.OperacaoId == operacaoId && a.Tipo == tipo)
                .OrderByDescending(a => a.CriadoEm).FirstOrDefault());

        public Task MarcarTodasLidasTrafego()
        {
            Itens.ForEach(a => a.LidaTrafego = true);
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;
    }
}
