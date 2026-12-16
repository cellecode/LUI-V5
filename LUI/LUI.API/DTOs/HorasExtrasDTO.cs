using System.ComponentModel.DataAnnotations;
using LUI.API.Validacoes;

namespace LUI.API.DTOs
{
    // Saida: espelha RegistroHorasExtrasMensal do front (setores = { "Centro": 48, ... })
    public class RegistroHorasExtrasDTO
    {
        public string Mes { get; set; } = string.Empty;
        public Dictionary<string, decimal> Setores { get; set; } = new();
        public DateTime AtualizadoEm { get; set; }
    }

    // Entrada do PUT /api/horas-extras/{mes}: o mes vem na rota
    public class HorasExtrasEntradaDTO : IValidatableObject
    {
        public const decimal LimiteDeHoras = 100000m;

        public Dictionary<string, decimal> Setores { get; set; } = new();

        // Regras do documento: pelo menos um setor e horas de 0 a 100000.
        public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
        {
            if (Setores == null || Setores.Count == 0)
            {
                yield return new ValidationResult("Informe as horas extras de pelo menos um setor.");
                yield break;
            }

            foreach (var (setor, horas) in Setores)
            {
                if (string.IsNullOrWhiteSpace(setor) || setor.Length > 60)
                    yield return new ValidationResult("O nome do setor é obrigatório e deve ter no máximo 60 caracteres.");

                if (horas < 0 || horas > LimiteDeHoras)
                    yield return new ValidationResult($"As horas do setor {setor} devem estar entre 0 e {LimiteDeHoras:0}.");
            }
        }
    }

    // Entrada do POST /api/horas-extras: o mes vem no corpo
    public class HorasExtrasCriacaoDTO : HorasExtrasEntradaDTO
    {
        [Required(ErrorMessage = "O mês é obrigatório")]
        [MesValido]
        public string Mes { get; set; } = string.Empty;
    }
}
