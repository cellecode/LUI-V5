namespace LUI.API.DTOs
{
    // Saida de GET /api/notificacoes (Notificacao em models.ts)
    public class NotificacaoDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Tipo { get; set; } = "alerta";     // alerta | info | sucesso
        public bool Lida { get; set; }
        public DateTime CriadaEm { get; set; }
        public string? Link { get; set; }
    }

    // Saida de GET /api/acidentes (AlertaAcidente em models.ts)
    public class AcidenteDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Motorista { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        // Classificar a gravidade nao e papel do sistema: sempre nulo.
        public string? Gravidade { get; set; }
        public bool Ciente { get; set; }
    }

    // PATCH /api/acidentes/{id}  { ciente }
    public class CienteDTO
    {
        public bool Ciente { get; set; }
    }
}
