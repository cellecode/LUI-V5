using System.ComponentModel.DataAnnotations;
using LUI.API.Utilitarios;

namespace LUI.API.Validacoes
{
    // [DataValida]: dia no formato aaaa-mm-dd, como o front envia (2026-03-15).
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class DataValidaAttribute : ValidationAttribute
    {
        public DataValidaAttribute() : base("Data inválida. Use o formato aaaa-mm-dd.") { }

        public override bool IsValid(object? value) => value is not string texto || Datas.TentarLerDia(texto, out _);
    }
}
