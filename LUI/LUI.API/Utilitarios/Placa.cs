using System.Text.RegularExpressions;

namespace LUI.API.Utilitarios
{
    public static class Placa
    {
        // Aceita o modelo antigo (ABC1234) e o Mercosul (ABC1D23).
        private static readonly Regex Formato = new("^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$", RegexOptions.Compiled);

        // "abc-1d23" -> "ABC1D23". A placa e guardada sempre assim.
        public static string Normalizar(string? texto) =>
            (texto ?? string.Empty).Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();

        public static bool EhValida(string? texto) => Formato.IsMatch(Normalizar(texto));
    }
}
