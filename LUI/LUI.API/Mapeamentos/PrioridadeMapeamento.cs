using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    // Traduz os valores da tarefa da administracao para os do quadro "Prioridades do gestor".
    public static class PrioridadeMapeamento
    {
        private static readonly Dictionary<string, string> Niveis = new()
        {
            [PrioridadeTarefaAdministracao.Imediata] = "imediato",
            [PrioridadeTarefaAdministracao.Urgente] = "urgente",
            [PrioridadeTarefaAdministracao.PoucoUrgente] = "pouco-urgente"
        };

        private static readonly Dictionary<string, string> Status = new()
        {
            [StatusTarefaAdministracao.Solicitadas] = "pendente",
            [StatusTarefaAdministracao.EmAndamento] = "em-andamento",
            [StatusTarefaAdministracao.Concluidas] = "concluido"
        };

        public static PrioridadeDTO ParaPrioridadeDto(this TarefaAdministracao t) => new()
        {
            Id = t.Id,
            Titulo = t.Nome,
            Observacao = t.Observacao,
            Responsavel = t.Responsavel,
            Prazo = t.Prazo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Nivel = Niveis.GetValueOrDefault(t.Prioridade, "urgente"),
            EntregueVia = t.EnviadoVia,
            StatusEnvio = Status.GetValueOrDefault(t.Status, "pendente")
        };

        // "em-andamento" -> "Em andamento"; null se o valor nao existir.
        public static string? StatusDaTarefa(string statusEnvio) =>
            Status.FirstOrDefault(par => par.Value == statusEnvio).Key;
    }
}
