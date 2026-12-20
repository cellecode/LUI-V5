using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace LUI.API.Configuracao
{
    // Limita as tentativas de login por endereco IP: sem isso daria para testar senhas sem parar
    // (a senha do primeiro acesso e o CPF, que tem poucas combinacoes provaveis).
    public static class LimiteLoginExtensions
    {
        public const string Politica = "login";
        public const int TentativasPorMinuto = 10;

        public static IServiceCollection AddLimiteDeLogin(this IServiceCollection services)
        {
            services.AddRateLimiter(opcoes =>
            {
                opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                opcoes.OnRejected = async (contexto, cancelamento) =>
                    await contexto.HttpContext.Response.WriteAsJsonAsync(
                        new { mensagem = "Muitas tentativas de login. Aguarde um minuto e tente de novo." },
                        cancelamento);

                opcoes.AddPolicy(Politica, http => RateLimitPartition.GetFixedWindowLimiter(
                    EnderecoDoCliente(http),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = TentativasPorMinuto,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
            });
            return services;
        }

        // Na nuvem (Render) a requisicao chega por um proxy: o IP do cliente vem em X-Forwarded-For.
        private static string EnderecoDoCliente(HttpContext http)
        {
            var encaminhado = http.Request.Headers["X-Forwarded-For"].ToString();
            if (!string.IsNullOrWhiteSpace(encaminhado))
                return encaminhado.Split(',')[0].Trim();
            return http.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";
        }
    }
}
