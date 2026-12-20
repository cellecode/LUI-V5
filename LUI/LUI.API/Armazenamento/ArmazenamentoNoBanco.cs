using LUI.API.Excecoes;
using LUI.API.Utilitarios;

namespace LUI.API.Armazenamento
{
    // Sem armazenamento configurado (ex.: desenvolvimento local): a imagem continua indo para
    // o banco como data URL, como antes. Em producao configure a secao "Armazenamento".
    public class ArmazenamentoNoBanco : IArmazenamentoImagens
    {
        public Task<string> Guardar(string dataUrl, string pasta, string nome, bool aceitaPdf = false)
        {
            if (ImagemDataUrl.Ler(dataUrl, aceitaPdf) == null)
                throw new RegraNegocioException(aceitaPdf
                    ? "Arquivo inválido. Envie uma foto (JPEG, PNG, WEBP ou GIF) ou um PDF de até 5 MB."
                    : "Imagem inválida. Envie uma foto JPEG, PNG, WEBP ou GIF de até 5 MB.");
            return Task.FromResult(dataUrl);
        }

        public Task Remover(string? url) => Task.CompletedTask;
    }
}
