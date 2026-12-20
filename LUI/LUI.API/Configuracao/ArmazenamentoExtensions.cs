using Amazon.Runtime;
using Amazon.S3;
using LUI.API.Armazenamento;

namespace LUI.API.Configuracao
{
    public static class ArmazenamentoExtensions
    {
        // Imagens num bucket S3 (R2, Supabase, B2, S3) quando a secao "Armazenamento" esta preenchida;
        // senao, no proprio banco. Trocar de servico e so trocar as variaveis de ambiente.
        public static IServiceCollection AddArmazenamentoDeImagens(this IServiceCollection services, IConfiguration configuracao)
        {
            var opcoes = configuracao.GetSection(OpcoesArmazenamento.Secao).Get<OpcoesArmazenamento>() ?? new();
            services.AddSingleton(opcoes);

            if (!opcoes.EstaConfigurado)
            {
                services.AddSingleton<IArmazenamentoImagens, ArmazenamentoNoBanco>();
                return services;
            }

            services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
                new BasicAWSCredentials(opcoes.ChaveAcesso, opcoes.ChaveSecreta),
                new AmazonS3Config
                {
                    ServiceURL = opcoes.ServiceUrl,
                    AuthenticationRegion = opcoes.Regiao,
                    ForcePathStyle = true,
                    // O Cloudflare R2 nao aceita as somas de verificacao automaticas do SDK novo.
                    RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                    ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
                }));
            services.AddSingleton<IArmazenamentoImagens, ArmazenamentoS3>();
            return services;
        }

        // Avisa no log quando a producao esta guardando imagens no banco.
        public static WebApplication AvisarSeArmazenamentoNoBanco(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment() &&
                app.Services.GetRequiredService<IArmazenamentoImagens>() is ArmazenamentoNoBanco)
            {
                app.Logger.LogWarning(
                    "Armazenamento de imagens não configurado: as fotos serão gravadas no banco. " +
                    "Defina Armazenamento__ServiceUrl, __Bucket, __ChaveAcesso, __ChaveSecreta e __UrlPublica.");
            }
            return app;
        }
    }
}
