using Amazon.S3;
using Amazon.S3.Model;
using LUI.API.Excecoes;
using LUI.API.Utilitarios;

namespace LUI.API.Armazenamento
{
    // Guarda as imagens num bucket compativel com S3 (Cloudflare R2, Supabase, B2, S3).
    // Cada arquivo recebe um nome impossivel de adivinhar e fica com acesso publico pela URL.
    public class ArmazenamentoS3 : IArmazenamentoImagens
    {
        private readonly IAmazonS3 _s3;
        private readonly OpcoesArmazenamento _opcoes;
        private readonly ILogger<ArmazenamentoS3> _log;

        public ArmazenamentoS3(IAmazonS3 s3, OpcoesArmazenamento opcoes, ILogger<ArmazenamentoS3> log)
        {
            _s3 = s3;
            _opcoes = opcoes;
            _log = log;
        }

        private string Base => _opcoes.UrlPublica.TrimEnd('/') + "/";

        public async Task<string> Guardar(string dataUrl, string pasta, string nome, bool aceitaPdf = false)
        {
            var imagem = ImagemDataUrl.Ler(dataUrl, aceitaPdf)
                ?? throw new RegraNegocioException(aceitaPdf
                    ? "Arquivo inválido. Envie uma foto (JPEG, PNG, WEBP ou GIF) ou um PDF de até 5 MB."
                    : "Imagem inválida. Envie uma foto JPEG, PNG, WEBP ou GIF de até 5 MB.");

            var chave = $"{pasta.Trim('/')}/{nome}-{Guid.NewGuid():N}.{imagem.Extensao}";
            using var conteudo = new MemoryStream(imagem.Bytes);

            await _s3.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _opcoes.Bucket,
                Key = chave,
                InputStream = conteudo,
                ContentType = imagem.TipoConteudo,
                // O nome nunca se repete: o navegador pode guardar a imagem em cache para sempre.
                Headers = { CacheControl = "public, max-age=31536000, immutable" },
                // Exigencias do Cloudflare R2 (os outros servicos tambem aceitam).
                // O SDK so permite desligar a assinatura do conteudo em HTTPS (o R2 e sempre HTTPS).
                DisablePayloadSigning = _opcoes.ServiceUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase),
                DisableDefaultChecksumValidation = true
            });

            return Base + chave;
        }

        public async Task Remover(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith(Base, StringComparison.Ordinal)) return;
            try
            {
                await _s3.DeleteObjectAsync(_opcoes.Bucket, url[Base.Length..]);
            }
            catch (AmazonS3Exception e)
            {
                // Sobrar um arquivo antigo no bucket nao pode impedir o usuario de trocar a foto.
                _log.LogWarning(e, "Não foi possível apagar a imagem antiga {Url}", url);
            }
        }
    }
}
