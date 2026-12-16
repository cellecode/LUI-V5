using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class TarefaMapeamento
    {
        public static TarefaDTO ParaDto(this Tarefa t) => new()
        {
            Id = t.Id,
            Titulo = t.Titulo,
            Responsavel = t.Responsavel,
            Prazo = t.Prazo,
            Status = t.Status,
            CriadaEm = t.CriadaEm
        };
    }
}
