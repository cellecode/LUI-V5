namespace LUI.API.Models
{
    // Jornada do motorista vista pelo trafego (Operacao em models.ts). Nasce no check-in do motorista
    // e termina ao finalizar, quando vira uma Viagem no historico.
    public class Operacao
    {
        public string Id { get; set; } = string.Empty;        // "o-<uuid>", gerado no aparelho (vale tambem offline)
        public int UsuarioId { get; set; }                    // motorista
        public string Motorista { get; set; } = string.Empty;
        public string MatriculaMotorista { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public string Rota { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;          // HH:mm previsto de saida
        public string HorarioRetorno { get; set; } = string.Empty;   // HH:mm previsto de volta
        public string Status { get; set; } = StatusOperacao.Checkin;
        public string? Alerta { get; set; }                   // atraso | acidente | null
        public DateTime? AlertaEm { get; set; }
        public int Progresso { get; set; }                    // 0-100
        public DateTime IniciadaEm { get; set; }
        public DateTime? FinalizadaEm { get; set; }
        // Pontos de coleta da rota copiados no check-in (JSON): mudar a rota depois nao mexe na jornada aberta.
        public string PontosColetaJson { get; set; } = "[]";
    }

    public static class StatusOperacao
    {
        public const string Checkin = "checkin";
        public const string EmRota = "emrota";
        public const string Concluido = "concluido";
    }

    public static class AlertaOperacao
    {
        public const string Atraso = "atraso";
        public const string Acidente = "acidente";

        public static readonly string[] Todos = { Atraso, Acidente };
    }

    public static class TipoVeiculoOperacao
    {
        public static readonly string[] Todos = { "Truck", "Toco", "Agilix" };
    }
}
