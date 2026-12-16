using System.Text;
using LUI.API.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace LUI.API.Configuracao
{
    public static class AutenticacaoExtensions
    {
        // JWT + politicas por perfil. A chave vem de Jwt:Key (producao: variavel Jwt__Key).
        public static IServiceCollection AddAutenticacaoJwt(this IServiceCollection services, IConfiguration configuracao)
        {
            var chave = configuracao["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(chave) || chave.Length < 32)
                throw new InvalidOperationException("Configure Jwt:Key com pelo menos 32 caracteres.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opcoes =>
                {
                    // Mantem os nomes dos claims exatamente como o TokenService escreveu ("sub", "role"...).
                    opcoes.MapInboundClaims = false;

                    opcoes.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(chave)),
                        ValidateIssuer = true,
                        ValidIssuer = configuracao["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuracao["Jwt:Audience"],
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,          // o token vale ate a hora exata
                        RoleClaimType = NomesDeClaims.Perfil,
                        NameClaimType = NomesDeClaims.Nome
                    };

                    // Depois da assinatura: confere se o usuario esta ativo e o token nao foi revogado.
                    opcoes.Events = new JwtBearerEvents { OnTokenValidated = ValidadorDeSessao.Validar };
                });

            services.AddAuthorization(Politicas.Registrar);
            return services;
        }
    }
}
