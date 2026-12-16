using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using LUI.API.Models;

namespace LUI.API.DTOs
{
    // Saida: espelha TarefaAdministracao do front
    public class TarefaAdministracaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Prazo { get; set; } = string.Empty;        // "15/03/2026"
        public string Observacao { get; set; } = string.Empty;
        public string Prioridade { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string FeitoPor { get; set; } = string.Empty;
        public string? EnviadoVia { get; set; }
        public string AtualizadaEm { get; set; } = string.Empty; // ISO 8601, ou "" se nunca atualizada
    }

    // Entrada do POST (NovaTarefaAdministracao do front)
    public class NovaTarefaAdministracaoDTO
    {
        [Required(ErrorMessage = "O nome da tarefa é obrigatório")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O prazo é obrigatório")]
        public string Prazo { get; set; } = string.Empty;        // "dd/mm/aaaa"

        [StringLength(1000, ErrorMessage = "A observação deve ter no máximo 1000 caracteres")]
        public string? Observacao { get; set; }

        [Required(ErrorMessage = "A prioridade é obrigatória")]
        [AllowedValues(PrioridadeTarefaAdministracao.Imediata, PrioridadeTarefaAdministracao.Urgente,
            PrioridadeTarefaAdministracao.PoucoUrgente,
            ErrorMessage = "Prioridade inválida. Use Imediata, Urgente ou Pouco urgente.")]
        public string Prioridade { get; set; } = string.Empty;
    }

    // Entrada do PATCH: so o que mudou. Administrador manda { prioridade };
    // trafego manda { status } e/ou { enviadoVia } (null limpa o canal).
    public class TarefaAdministracaoParcialDTO
    {
        public string? Status { get; set; }
        public string? Prioridade { get; set; }
        public string? Responsavel { get; set; }   // so o trafego (quadro "Prioridades do gestor")

        private string? _enviadoVia;

        // O setter so roda quando o campo vem no JSON; assim da para diferenciar
        // "enviadoVia": null (limpar) de campo ausente (nao mexer).
        public string? EnviadoVia
        {
            get => _enviadoVia;
            set { _enviadoVia = value; EnviadoViaInformado = true; }
        }

        [JsonIgnore]
        public bool EnviadoViaInformado { get; private set; }
    }
}
