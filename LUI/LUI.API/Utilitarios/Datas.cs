using System.Globalization;
using System.Text.RegularExpressions;

namespace LUI.API.Utilitarios
{
    public static class Datas
    {
        private static readonly Regex FormatoMes = new(@"^\d{4}-(0[1-9]|1[0-2])$", RegexOptions.Compiled);

        // "2026-03" (mes) — usado como chave dos registros mensais
        public static bool MesEhValido(string? mes) => mes != null && FormatoMes.IsMatch(mes);

        // "2026-03-15" (dia), o formato que o front envia
        public static bool TentarLerDia(string? texto, out DateOnly dia) =>
            DateOnly.TryParseExact(texto, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dia);

        public static DateOnly LerDia(string texto) =>
            DateOnly.ParseExact(texto, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
