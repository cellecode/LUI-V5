namespace LUI.API.Models
{
    // Tarefa que o administrador envia ao trafego (TarefaAdministracao em models.ts).
    // O administrador cria e muda a prioridade; o trafego muda o status e informa por onde enviou.
    public class TarefaAdministracao
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateOnly Prazo { get; set; }
        public string Observacao { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;  // definido pelo trafego no quadro "Prioridades do gestor"
        public string Prioridade { get; set; } = PrioridadeTarefaAdministracao.Urgente;
        public string Status { get; set; } = StatusTarefaAdministracao.Solicitadas;
        public string? EnviadoVia { get; set; }             // CanalEnvio, ou null enquanto nao informado
        public string FeitoPor { get; set; } = string.Empty; // agente de trafego da ultima atualizacao
        public DateTime? AtualizadaEm { get; set; }          // null se o trafego nunca atualizou
        public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    }
}
