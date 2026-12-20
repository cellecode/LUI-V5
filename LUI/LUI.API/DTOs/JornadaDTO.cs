using System.ComponentModel.DataAnnotations;

namespace LUI.API.DTOs
{
    // Saida: espelha Operacao do front
    public class OperacaoDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public string Motorista { get; set; } = string.Empty;
        public string Rota { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Alerta { get; set; }
        public int Progresso { get; set; }
        public string MatriculaMotorista { get; set; } = string.Empty;
        public DateTime IniciadaEm { get; set; }
        public string HorarioRetorno { get; set; } = string.Empty;
        public DateTime? AlertaEm { get; set; }
        // Pontos de coleta da rota (cadastro de Rotas do trafego), copiados no check-in.
        public List<PontoColetaDTO> PontosColeta { get; set; } = new();
    }

    public class PontoColetaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
    }

    // POST /api/jornadas (NovaJornada do front): dados da linha do motorista na escala publicada
    public class NovaJornadaDTO
    {
        // Placa, tipo, rota e horarios: so informativos. A API usa os da escala publicada
        // do motorista (o app manda os mesmos valores; apps antigos continuam funcionando).
        public string? Placa { get; set; }
        public string? TipoVeiculo { get; set; }
        public string? Rota { get; set; }
        public string? Horario { get; set; }
        public string? HorarioRetorno { get; set; }

        // Preenchidos pelo app (tambem quando o check-in foi feito sem internet e enviado depois)
        [StringLength(60)]
        public string? Id { get; set; }
        public DateTime? IniciadaEm { get; set; }
    }

    // PATCH /api/jornadas/{id}  { progresso }
    public class ProgressoJornadaDTO
    {
        [Range(0, 100, ErrorMessage = "O progresso deve ficar entre 0 e 100")]
        public int Progresso { get; set; }
    }

    // POST /api/jornadas/{id}/finalizar (FimJornada do front)
    public class FimJornadaDTO
    {
        public Dictionary<string, string> ChecklistEntrada { get; set; } = new();
        public Dictionary<string, string> ChecklistRetorno { get; set; } = new();

        [StringLength(1000, ErrorMessage = "A observação deve ter no máximo 1000 caracteres")]
        public string? ObservacaoEntrada { get; set; }

        public List<PontoFimJornadaDTO> Pontos { get; set; } = new();
        public List<string> TiposDefeito { get; set; } = new();

        [StringLength(1000, ErrorMessage = "A descrição do defeito deve ter no máximo 1000 caracteres")]
        public string? DescricaoDefeito { get; set; }

        // Nome do arquivo do comprovante do bafometro.
        [StringLength(200)]
        public string? ComprovanteBafometro { get; set; }

        // O comprovante em si (foto ou PDF, como data URL). Vai para o armazenamento e fica
        // como o primeiro anexo da viagem, antes das fotos dos pontos de coleta.
        [StringLength(8_000_000, ErrorMessage = "O comprovante do bafômetro é grande demais.")]
        public string? ComprovanteBafometroArquivo { get; set; }

        // Peso coletado na viagem (kg), informado no checklist de retorno.
        // Opcional aqui para aceitar jornadas antigas da fila offline; o app exige o campo.
        [Range(0, 100000, ErrorMessage = "O peso coletado deve estar entre 0 e 100.000 kg")]
        public decimal? PesoColetadoKg { get; set; }

        public List<string> Agentes { get; set; } = new();
        public DateTime? FinalizadaEm { get; set; }
    }

    public class PontoFimJornadaDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;   // data URL reduzida
    }

    public class PontosGanhosDTO
    {
        public string Regra { get; set; } = string.Empty;
        public int Pontos { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    // Resposta do finalizar: { operacao, usuario, pontos }
    public class RespostaFinalizarDTO
    {
        public OperacaoDTO Operacao { get; set; } = new();
        public UsuarioSessaoDTO Usuario { get; set; } = new();
        public List<PontosGanhosDTO> Pontos { get; set; } = new();
    }

    // POST /api/alertas  { tipo }
    public class AlertaDTO
    {
        [Required(ErrorMessage = "O tipo do alerta é obrigatório")]
        public string Tipo { get; set; } = string.Empty;
    }

    public class RespostaAlertaDTO
    {
        public bool Ok { get; set; } = true;
        public OperacaoDTO? Operacao { get; set; }
    }

    // PATCH /api/operacoes/{id}  { alerta: null }: o trafego atende o chamado
    public class OperacaoParcialDTO
    {
        public string? Alerta { get; set; }
    }

    // ─── Viagens (historico) ───
    public class ViagemDTO
    {
        public string Id { get; set; } = string.Empty;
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
        public List<SecaoChecklistDTO> Checklist { get; set; } = new();
        public DateTime ChecklistEnviadoEm { get; set; }
        public List<ObservacaoChecklistDTO> ObservacoesChecklist { get; set; } = new();
        public int PontosRanking { get; set; }
        public RequerimentoManutencaoDTO? RequerimentoManutencao { get; set; }
        public List<string> Agentes { get; set; } = new();
        public List<FotoViagemDTO> Fotos { get; set; } = new();
    }

    public class SecaoChecklistDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Etapa { get; set; } = string.Empty;      // ida | volta
        public List<ItemChecklistDTO> Itens { get; set; } = new();
    }

    public class ItemChecklistDTO
    {
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;   // conforme | nao-conforme | nao-se-aplica
        public string Observacao { get; set; } = string.Empty;
    }

    public class ObservacaoChecklistDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
    }

    public class RequerimentoManutencaoDTO
    {
        public List<string> Tipos { get; set; } = new();
        public string Descricao { get; set; } = string.Empty;
    }

    public class FotoViagemDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Legenda { get; set; } = string.Empty;
        public DateTime EnviadaEm { get; set; }
    }
}
