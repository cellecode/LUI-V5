using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IVeiculoRepository
    {
        Task<List<VeiculoManutencao>> Listar(string? busca, string? gravidade, string? status);
        Task<VeiculoManutencao?> BuscarPorId(int id);

        // Existe outra ocorrencia aberta (nao resolvida) para a placa?
        Task<bool> ExisteOcorrenciaAberta(string placa, int? ignorarId = null);

        Task Adicionar(VeiculoManutencao veiculo);
        Task Salvar();
        Task Remover(VeiculoManutencao veiculo);
    }
}
