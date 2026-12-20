using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using LUI.API.Armazenamento;
using LUI.API.Excecoes;
using LUI.API.Utilitarios;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LUI.Tests
{
    public class ArmazenamentoTests
    {
        private const string Jpeg = "data:image/jpeg;base64,/9j/4AAQ";

        [Fact]
        public void Le_data_url_de_imagem()
        {
            var imagem = ImagemDataUrl.Ler(Jpeg)!;

            Assert.Equal("image/jpeg", imagem.TipoConteudo);
            Assert.Equal("jpg", imagem.Extensao);
            Assert.Equal(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 }, imagem.Bytes);
        }

        [Theory]
        [InlineData("data:image/svg+xml;base64,PHN2Zz4=")]   // SVG pode carregar script
        [InlineData("data:text/html;base64,PGgxPg==")]
        [InlineData("data:image/png;base64,@@@")]
        [InlineData("data:image/png;base64,")]
        [InlineData("https://exemplo.com/a.png")]
        [InlineData("")]
        public void Recusa_o_que_nao_e_imagem_valida(string texto) => Assert.Null(ImagemDataUrl.Ler(texto));

        [Fact]
        public void Pdf_so_e_aceito_quando_permitido()
        {
            const string pdf = "data:application/pdf;base64,JVBERi0=";

            Assert.Null(ImagemDataUrl.Ler(pdf));   // foto de perfil, logo, pontos de coleta
            var comprovante = ImagemDataUrl.Ler(pdf, aceitaPdf: true)!;   // comprovante do bafometro
            Assert.Equal("application/pdf", comprovante.TipoConteudo);
            Assert.Equal("pdf", comprovante.Extensao);
        }

        [Fact]
        public void Recusa_imagem_maior_que_5_MB()
        {
            var grande = "data:image/png;base64," + Convert.ToBase64String(new byte[ImagemDataUrl.TamanhoMaximoBytes + 1]);
            Assert.Null(ImagemDataUrl.Ler(grande));
        }

        [Fact]
        public async Task Sem_armazenamento_configurado_a_imagem_fica_no_banco()
        {
            var noBanco = new ArmazenamentoNoBanco();

            Assert.Equal(Jpeg, await noBanco.Guardar(Jpeg, "perfis/1", "foto"));
            await Assert.ThrowsAsync<RegraNegocioException>(() => noBanco.Guardar("data:image/svg+xml;base64,PHN2Zz4=", "x", "y"));
        }

        [Fact]
        public async Task S3_envia_a_imagem_e_devolve_a_url_publica()
        {
            var s3 = new S3Falso();
            var armazenamento = Criar(s3);

            var url = await armazenamento.Guardar(Jpeg, "viagens/v-1", "f-1");

            var pedido = Assert.Single(s3.Enviados);
            Assert.Equal("lui-fotos", pedido.BucketName);
            Assert.Matches(@"^viagens/v-1/f-1-[0-9a-f]{32}\.jpg$", pedido.Key);   // nome impossivel de adivinhar
            Assert.Equal("image/jpeg", pedido.ContentType);
            Assert.Equal("public, max-age=31536000, immutable", pedido.Headers.CacheControl);
            Assert.True(pedido.DisablePayloadSigning);   // exigido pelo Cloudflare R2
            Assert.Equal("https://pub-123.r2.dev/" + pedido.Key, url);
        }

        [Fact]
        public async Task S3_recusa_imagem_invalida_sem_enviar_nada()
        {
            var s3 = new S3Falso();

            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                Criar(s3).Guardar("data:image/svg+xml;base64,PHN2Zz4=", "perfis/1", "foto"));
            Assert.Empty(s3.Enviados);
        }

        [Fact]
        public async Task S3_apaga_so_imagens_do_proprio_bucket()
        {
            var s3 = new S3Falso();
            var armazenamento = Criar(s3);

            await armazenamento.Remover("https://pub-123.r2.dev/perfis/1/foto-abc.jpg");
            await armazenamento.Remover("data:image/jpeg;base64,/9j/4AAQ");   // foto antiga, de quando ficava no banco
            await armazenamento.Remover("https://outro-site.com/foto.jpg");
            await armazenamento.Remover(null);

            Assert.Equal(new[] { "perfis/1/foto-abc.jpg" }, s3.Apagados);
        }

        private static ArmazenamentoS3 Criar(S3Falso s3) => new(s3, new OpcoesArmazenamento
        {
            ServiceUrl = "https://conta.r2.cloudflarestorage.com",
            Bucket = "lui-fotos",
            ChaveAcesso = "chave",
            ChaveSecreta = "segredo",
            UrlPublica = "https://pub-123.r2.dev/"
        }, NullLogger<ArmazenamentoS3>.Instance);

        // Cliente S3 que nao sai da maquina: so registra os pedidos.
        private class S3Falso : AmazonS3Client
        {
            public List<PutObjectRequest> Enviados { get; } = new();
            public List<string> Apagados { get; } = new();

            public S3Falso() : base(new BasicAWSCredentials("a", "b"),
                new AmazonS3Config { ServiceURL = "https://conta.r2.cloudflarestorage.com", AuthenticationRegion = "auto" }) { }

            public override Task<PutObjectResponse> PutObjectAsync(PutObjectRequest request, CancellationToken cancellationToken = default)
            {
                Enviados.Add(request);
                return Task.FromResult(new PutObjectResponse());
            }

            public override Task<DeleteObjectResponse> DeleteObjectAsync(string bucketName, string key, CancellationToken cancellationToken = default)
            {
                Apagados.Add(key);
                return Task.FromResult(new DeleteObjectResponse());
            }
        }
    }
}
