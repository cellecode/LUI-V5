namespace LUI.API.Armazenamento
{
    // Onde ficam as imagens (fotos da viagem, foto de perfil, logo). O banco guarda so a URL.
    public interface IArmazenamentoImagens
    {
        // Recebe a imagem como data URL e devolve a URL publica onde ela ficou.
        // Lanca RegraNegocioException se o texto nao for uma imagem valida.
        // aceitaPdf: tambem aceita PDF (comprovante do bafometro).
        Task<string> Guardar(string dataUrl, string pasta, string nome, bool aceitaPdf = false);

        // Apaga uma imagem guardada antes (troca ou remocao). Ignora URLs que nao sao deste armazenamento.
        Task Remover(string? url);
    }
}
