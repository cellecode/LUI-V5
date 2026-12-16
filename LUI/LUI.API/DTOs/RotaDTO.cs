using System.ComponentModel.DataAnnotations;

namespace LUI.API.DTOs
{
    // Saida: espelha Rota do front
    public class RotaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public List<PontoRotaDTO> Pontos { get; set; } = new();
        public DateTime AtualizadaEm { get; set; }
    }

    // Um ponto de coleta (entrada e saida): bairro e rua onde fica a cacamba
    public class PontoRotaDTO
    {
        [StringLength(120, ErrorMessage = "O bairro deve ter no máximo 120 caracteres")]
        public string? Nome { get; set; }

        [StringLength(200, ErrorMessage = "A rua deve ter no máximo 200 caracteres")]
        public string? Endereco { get; set; }
    }

    // Entrada do POST e do PUT (DadosRota do front)
    public class RotaEntradaDTO
    {
        [Required(ErrorMessage = "O nome da rota é obrigatório")]
        [StringLength(120, ErrorMessage = "O nome da rota deve ter no máximo 120 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O setor é obrigatório")]
        [StringLength(120, ErrorMessage = "O setor deve ter no máximo 120 caracteres")]
        public string Setor { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "A rota pode ter no máximo 200 pontos de coleta")]
        public List<PontoRotaDTO> Pontos { get; set; } = new();
    }
}
