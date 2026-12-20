namespace LUI.API.Armazenamento
{
    // Secao "Armazenamento" da configuracao (no Render: Armazenamento__ServiceUrl, etc.).
    // Qualquer servico compativel com S3: Cloudflare R2, Supabase Storage, Backblaze B2, Amazon S3.
    public class OpcoesArmazenamento
    {
        public const string Secao = "Armazenamento";

        // Endpoint S3. R2: https://<ID_DA_CONTA>.r2.cloudflarestorage.com
        public string ServiceUrl { get; set; } = string.Empty;

        // Regiao usada na assinatura. R2: "auto".
        public string Regiao { get; set; } = "auto";

        public string Bucket { get; set; } = string.Empty;
        public string ChaveAcesso { get; set; } = string.Empty;
        public string ChaveSecreta { get; set; } = string.Empty;

        // Endereco publico do bucket, sem barra no fim. R2: https://pub-xxxx.r2.dev ou um dominio proprio.
        public string UrlPublica { get; set; } = string.Empty;

        public bool EstaConfigurado =>
            !string.IsNullOrWhiteSpace(ServiceUrl) && !string.IsNullOrWhiteSpace(Bucket) &&
            !string.IsNullOrWhiteSpace(ChaveAcesso) && !string.IsNullOrWhiteSpace(ChaveSecreta) &&
            !string.IsNullOrWhiteSpace(UrlPublica);
    }
}
