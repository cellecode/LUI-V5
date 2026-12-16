using System.ComponentModel.DataAnnotations;
using LUI.API.Utilitarios;

namespace LUI.API.Validacoes
{
    // [PlacaValida]: aceita ABC1234 e ABC1D23, com ou sem hifen.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class PlacaValidaAttribute : ValidationAttribute
    {
        public PlacaValidaAttribute() : base("Placa inválida. Use o formato ABC1234 ou ABC1D23.") { }

        // Valor nulo passa: quem exige o campo e o [Required].
        public override bool IsValid(object? value) => value is not string texto || Placa.EhValida(texto);
    }
}
