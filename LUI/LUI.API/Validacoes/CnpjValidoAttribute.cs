using System.ComponentModel.DataAnnotations;
using LUI.API.Utilitarios;

namespace LUI.API.Validacoes
{
    // [CnpjValido]: 14 digitos e digitos verificadores corretos (sera usado no cadastro da empresa).
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class CnpjValidoAttribute : ValidationAttribute
    {
        public CnpjValidoAttribute() : base("CNPJ inválido.") { }

        public override bool IsValid(object? value) => value is not string texto || Cnpj.EhValido(texto);
    }
}
