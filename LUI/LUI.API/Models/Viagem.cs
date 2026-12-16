namespace LUI.API.Models
{
    // Viagem concluida (historico). As partes com varias linhas (checklist, fotos, agentes...)
    // ficam guardadas em JSON: sao lidas sempre inteiras, junto com a viagem.
    public class Viagem
    {
        public string Id { get; set; } = string.Empty;        // "v-<uuid>"
        public string OperacaoId { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string Motorista { get; set; } = string.Empty;
        public string MatriculaMotorista { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public string Rota { get; set; } = string.Empty;
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public decimal DistanciaKm { get; set; }
        public decimal PesoColetadoKg { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public DateTime ChecklistEnviadoEm { get; set; }
        public int PontosRanking { get; set; }
        public string ComprovanteBafometro { get; set; } = string.Empty;

        public string ChecklistJson { get; set; } = "[]";
        public string ObservacoesChecklistJson { get; set; } = "[]";
        public string? RequerimentoJson { get; set; }
        public string AgentesJson { get; set; } = "[]";
        public string FotosJson { get; set; } = "[]";
        public string GanhosJson { get; set; } = "[]";        // pontos regra por regra (devolvidos ao finalizar)
    }
}
