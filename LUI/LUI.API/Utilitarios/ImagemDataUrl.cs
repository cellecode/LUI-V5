using System.Text.RegularExpressions;

namespace LUI.API.Utilitarios
{
    // Imagem enviada pelo app como data URL: "data:image/jpeg;base64,/9j/4AAQ...".
    public sealed record ImagemDataUrl(string TipoConteudo, string Extensao, byte[] Bytes)
    {
        public const int TamanhoMaximoBytes = 5 * 1024 * 1024;

        private static readonly Regex Formato = new(
            @"^data:(image/(?:jpeg|png|webp|gif));base64,([A-Za-z0-9+/=\s]+)$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Dictionary<string, string> Extensoes = new()
        {
            ["image/jpeg"] = "jpg",
            ["image/png"] = "png",
            ["image/webp"] = "webp",
            ["image/gif"] = "gif"
        };

        public static bool EhDataUrl(string? texto) =>
            texto != null && texto.StartsWith("data:image/", StringComparison.Ordinal);

        // Devolve null se nao for uma imagem valida (tipo aceito, base64 correto, ate 5 MB).
        public static ImagemDataUrl? Ler(string? texto)
        {
            if (string.IsNullOrEmpty(texto)) return null;
            var m = Formato.Match(texto);
            if (!m.Success) return null;

            byte[] bytes;
            try { bytes = Convert.FromBase64String(m.Groups[2].Value); }
            catch (FormatException) { return null; }

            if (bytes.Length == 0 || bytes.Length > TamanhoMaximoBytes) return null;

            var tipo = m.Groups[1].Value;
            return new ImagemDataUrl(tipo, Extensoes[tipo], bytes);
        }
    }
}
