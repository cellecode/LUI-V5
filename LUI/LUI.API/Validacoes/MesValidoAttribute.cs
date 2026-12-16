using System.ComponentModel.DataAnnotations;
using LUI.API.Utilitarios;

namespace LUI.API.Validacoes
{
    // [MesValido]: yyyy-MM, como 2026-03.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class MesValidoAttribute : ValidationAttribute
    {
        public MesValidoAttribute() : base("Mês inválido. Use o formato aaaa-mm, por exemplo 2026-03.") { }

        public override bool IsValid(object? value) => value is not string texto || Datas.MesEhValido(texto);
    }
}
