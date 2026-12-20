using LUI.API.Armazenamento;

namespace LUI.Tests.Fakes
{
    // Finge o bucket: guarda o que foi enviado e devolve uma URL publica de mentira.
    public class ArmazenamentoImagensFalso : IArmazenamentoImagens
    {
        public const string Base = "https://arquivos.teste/";

        public List<(string Pasta, string Nome, string DataUrl)> Guardadas { get; } = new();
        public List<string?> Removidas { get; } = new();

        public Task<string> Guardar(string dataUrl, string pasta, string nome, bool aceitaPdf = false)
        {
            Guardadas.Add((pasta, nome, dataUrl));
            var extensao = dataUrl.StartsWith("data:application/pdf", StringComparison.Ordinal) ? "pdf" : "jpg";
            return Task.FromResult($"{Base}{pasta}/{nome}-{Guardadas.Count}.{extensao}");
        }

        public Task Remover(string? url)
        {
            Removidas.Add(url);
            return Task.CompletedTask;
        }
    }
}
