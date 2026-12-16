using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    // Registros mensais da administracao (custos e horas extras)
    public static class RegistroMapeamento
    {
        public static RegistroCustoDTO ParaDto(this RegistroCustoMensal r) => new()
        {
            Mes = r.Mes,
            Avarias = r.Avarias,
            Custo = r.Custo,
            AtualizadoEm = r.AtualizadoEm
        };

        public static RegistroHorasExtrasDTO ParaDto(this RegistroHorasExtrasMensal r) => new()
        {
            Mes = r.Mes,
            Setores = r.Setores.OrderBy(s => s.Setor).ToDictionary(s => s.Setor, s => s.Horas),
            AtualizadoEm = r.AtualizadoEm
        };
    }
}
