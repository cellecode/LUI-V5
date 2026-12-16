using System.ComponentModel.DataAnnotations;
using LUI.API.Models;
using LUI.API.Validacoes;

namespace LUI.API.DTOs
{
    // Saida: espelha VeiculoManutencao do front
    public class VeiculoDTO
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Equipamento { get; set; } = string.Empty;
        public string Defeito { get; set; } = string.Empty;
        public string Gravidade { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateOnly RegistradoEm { get; set; }      // sai como "2026-03-15"
    }

    // Entrada do POST e do PUT (NovoVeiculoManutencao do front)
    public class VeiculoEntradaDTO
    {
        [Required(ErrorMessage = "A placa é obrigatória")]
        [PlacaValida]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "O equipamento é obrigatório")]
        [StringLength(120, ErrorMessage = "O equipamento deve ter no máximo 120 caracteres")]
        public string Equipamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "O defeito é obrigatório")]
        [StringLength(500, ErrorMessage = "O defeito deve ter no máximo 500 caracteres")]
        public string Defeito { get; set; } = string.Empty;

        [Required(ErrorMessage = "A gravidade é obrigatória")]
        [AllowedValues(GravidadeDefeito.Grave, GravidadeDefeito.Medio, GravidadeDefeito.Simples,
            ErrorMessage = "Gravidade inválida. Use grave, medio ou simples.")]
        public string Gravidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de registro é obrigatória")]
        [DataValida]
        public string RegistradoEm { get; set; } = string.Empty;
    }

    // Entrada do PATCH /api/frota/{id}: o front manda so o que mudou
    // ({ "status": "analise" } ao arrastar no quadro, ou os campos editados).
    public class VeiculoParcialDTO
    {
        public string? Placa { get; set; }
        public string? Equipamento { get; set; }
        public string? Defeito { get; set; }
        public string? Gravidade { get; set; }
        public string? Status { get; set; }
        public string? RegistradoEm { get; set; }
    }

    // Entrada do PATCH que move a ocorrencia no quadro
    public class StatusManutencaoDTO
    {
        [Required(ErrorMessage = "O status é obrigatório")]
        [AllowedValues(StatusManutencao.Pendente, StatusManutencao.Analise, StatusManutencao.Resolvido,
            ErrorMessage = "Status inválido. Use pendente, analise ou resolvido.")]
        public string Status { get; set; } = string.Empty;
    }
}
