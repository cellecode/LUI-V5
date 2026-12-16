using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class TarefaAdministracaoMapeamento
    {
        public static TarefaAdministracaoDTO ParaDto(this TarefaAdministracao t) => new()
        {
            Id = t.Id,
            Nome = t.Nome,
            Prazo = t.Prazo.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            Observacao = t.Observacao,
            Prioridade = t.Prioridade,
            Status = t.Status,
            FeitoPor = t.FeitoPor,
            EnviadoVia = t.EnviadoVia,
            AtualizadaEm = t.AtualizadaEm.HasValue
                ? DateTime.SpecifyKind(t.AtualizadaEm.Value, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture)
                : string.Empty
        };
    }
}
