using System.ComponentModel.DataAnnotations;
using LUI.API.Utilitarios;

namespace LUI.API.Validacoes
{
    // [CpfValido]: 11 digitos e digitos verificadores corretos.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class CpfValidoAttribute : ValidationAttribute
    {
        public CpfValidoAttribute() : base("CPF inválido.") { }

        public override bool IsValid(object? value) => value is not string texto || Cpf.EhValido(texto);
    }
}
