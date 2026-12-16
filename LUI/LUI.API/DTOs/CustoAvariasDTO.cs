using System.ComponentModel.DataAnnotations;
using LUI.API.Validacoes;

namespace LUI.API.DTOs
{
    // Saida: espelha RegistroCustoMensal do front
    public class RegistroCustoDTO
    {
        public string Mes { get; set; } = string.Empty;
        public int Avarias { get; set; }
        public decimal Custo { get; set; }
        public DateTime AtualizadoEm { get; set; }
    }

    // Entrada do PUT /api/custos-avarias/{mes}: o mes vem na rota
    public class CustoEntradaDTO
    {
        [Range(0, 100000, ErrorMessage = "As avarias devem ser um número inteiro entre 0 e 100000")]
        public int Avarias { get; set; }

        [Range(0, 999999999.99, ErrorMessage = "O custo deve estar entre 0 e 999999999,99")]
        public decimal Custo { get; set; }
    }

    // Entrada do POST /api/custos-avarias: o mes vem no corpo
    public class CustoCriacaoDTO : CustoEntradaDTO
    {
        [Required(ErrorMessage = "O mês é obrigatório")]
        [MesValido]
        public string Mes { get; set; } = string.Empty;
    }
}
