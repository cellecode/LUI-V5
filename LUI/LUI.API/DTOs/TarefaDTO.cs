using System.ComponentModel.DataAnnotations;
using LUI.API.Models;
using LUI.API.Validacoes;

namespace LUI.API.DTOs
{
    // Saida: espelha Tarefa do front
    public class TarefaDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
        public DateOnly Prazo { get; set; }             // sai como "2026-03-15"
        public string Status { get; set; } = string.Empty;
        public DateTime CriadaEm { get; set; }
    }

    // Entrada do POST e do PUT (NovaTarefa do front)
    public class TarefaEntradaDTO
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O responsável é obrigatório")]
        [StringLength(120, ErrorMessage = "O responsável deve ter no máximo 120 caracteres")]
        public string Responsavel { get; set; } = string.Empty;

        [Required(ErrorMessage = "O prazo é obrigatório")]
        [DataValida]
        public string Prazo { get; set; } = string.Empty;
    }

    // Entrada do PATCH /api/tarefas/{id}: so o que mudou (status ao arrastar, ou campos editados)
    public class TarefaParcialDTO
    {
        public string? Titulo { get; set; }
        public string? Responsavel { get; set; }
        public string? Prazo { get; set; }
        public string? Status { get; set; }
    }

    // Entrada do PATCH que move a tarefa de coluna
    public class StatusTarefaDTO
    {
        [Required(ErrorMessage = "O status é obrigatório")]
        [AllowedValues(StatusTarefa.Pendente, StatusTarefa.Progresso, StatusTarefa.Concluido,
            ErrorMessage = "Status inválido. Use pendente, progresso ou concluido.")]
        public string Status { get; set; } = string.Empty;
    }
}
