using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.Tests.Fakes
{
    // Repositorio "de mentira" que guarda tudo em memoria. Assim o Service e testado
    // sem MySQL: o teste fica rapido e so depende da regra de negocio.
    public class VeiculoRepositoryFalso : IVeiculoRepository
    {
        public List<VeiculoManutencao> Registros { get; } = new();
        private int _proximoId = 1;

        public Task<List<VeiculoManutencao>> Listar(string? busca, string? gravidade, string? status) =>
            Task.FromResult(Registros.ToList());

        public Task<VeiculoManutencao?> BuscarPorId(int id) =>
            Task.FromResult(Registros.FirstOrDefault(v => v.Id == id));

        public Task<bool> ExisteOcorrenciaAberta(string placa, int? ignorarId = null) =>
            Task.FromResult(Registros.Any(v => v.Placa == placa
                                            && v.Status != StatusManutencao.Resolvido
                                            && v.Id != ignorarId));

        public Task Adicionar(VeiculoManutencao veiculo)
        {
            veiculo.Id = _proximoId++;
            Registros.Add(veiculo);
            return Task.CompletedTask;
        }

        public Task Salvar() => Task.CompletedTask;

        public Task Remover(VeiculoManutencao veiculo)
        {
            Registros.Remove(veiculo);
            return Task.CompletedTask;
        }
    }
}
