using System.ComponentModel.DataAnnotations;

namespace LUI.API.DTOs
{
    // Saida: espelha Escala do front
    public class EscalaDTO
    {
        public int Id { get; set; }
        public string Data { get; set; } = string.Empty;          // "2026-12-16"
        public string Turno { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<LinhaEscalaDTO> Linhas { get; set; } = new();
        public DateTime CriadaEm { get; set; }
        public DateTime? PublicadaEm { get; set; }
    }

    // Uma linha da escala (LinhaEscala do front). Usada na entrada e na saida.
    public class LinhaEscalaDTO
    {
        [StringLength(120, ErrorMessage = "O fiscal deve ter no máximo 120 caracteres")]
        public string? Fiscal { get; set; }

        // Id do motorista (usuarios.Id). Na saida, Condutor traz o nome atual do cadastro.
        public int? CondutorId { get; set; }

        [StringLength(120, ErrorMessage = "O condutor deve ter no máximo 120 caracteres")]
        public string? Condutor { get; set; }

        [StringLength(10, ErrorMessage = "Placa inválida")]
        public string? Placa { get; set; }

        [StringLength(40, ErrorMessage = "O veículo deve ter no máximo 40 caracteres")]
        public string? TipoVeiculo { get; set; }

        [StringLength(120, ErrorMessage = "O setor deve ter no máximo 120 caracteres")]
        public string? Setor { get; set; }

        [StringLength(120, ErrorMessage = "A destinação deve ter no máximo 120 caracteres")]
        public string? Destinacao { get; set; }

        public string? Saida { get; set; }
        public string? Chegada { get; set; }

        [Range(0, 1000000, ErrorMessage = "O peso deve ser um número positivo")]
        public decimal? Peso1 { get; set; }

        [Range(0, 1000000, ErrorMessage = "O peso deve ser um número positivo")]
        public decimal? Peso2 { get; set; }
    }

    // Motorista que pode ser escolhido como condutor (GET /api/escalas/condutores)
    public class CondutorDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
    }

    // Entrada do POST e do PUT (DadosEscala do front)
    public class EscalaEntradaDTO
    {
        [Required(ErrorMessage = "A data é obrigatória")]
        public string Data { get; set; } = string.Empty;

        [Required(ErrorMessage = "O turno é obrigatório")]
        public string Turno { get; set; } = string.Empty;

        [Required(ErrorMessage = "O status é obrigatório")]
        public string Status { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "A escala pode ter no máximo 100 veículos")]
        public List<LinhaEscalaDTO> Linhas { get; set; } = new();
    }
}
