using LUI.API.Excecoes;
using LUI.API.Utilitarios;

namespace LUI.API.Armazenamento
{
    // Sem armazenamento configurado (ex.: desenvolvimento local): a imagem continua indo para
    // o banco como data URL, como antes. Em producao configure a secao "Armazenamento".
    public class ArmazenamentoNoBanco : IArmazenamentoImagens
    {
        public Task<string> Guardar(string dataUrl, string pasta, string nome)
        {
            if (ImagemDataUrl.Ler(dataUrl) == null)
                throw new RegraNegocioException("Imagem inválida. Envie uma foto JPEG, PNG, WEBP ou GIF de até 5 MB.");
            return Task.FromResult(dataUrl);
        }

        public Task Remover(string? url) => Task.CompletedTask;
    }
}
