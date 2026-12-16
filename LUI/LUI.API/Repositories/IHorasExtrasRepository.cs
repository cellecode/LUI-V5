using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IHorasExtrasRepository
    {
        Task<List<RegistroHorasExtrasMensal>> Listar();
        Task<RegistroHorasExtrasMensal?> BuscarPorMes(string mes);
        Task Adicionar(RegistroHorasExtrasMensal registro);

        // Troca todas as linhas de setor do mes pelas novas, numa unica gravacao.
        Task SubstituirSetores(RegistroHorasExtrasMensal registro, IEnumerable<HoraExtraSetor> novosSetores);

        // Apaga o mes; as linhas de setor saem junto (cascata no banco).
        Task Remover(RegistroHorasExtrasMensal registro);
    }
}
