using LUI.API.Data;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Configuracao
{
    public static class BancoDeDadosExtensions
    {
        // PostgreSQL com Npgsql (em producao, o Supabase).
        // Local: vem do appsettings.Development.json
        // Producao: vem da variavel de ambiente ConnectionStrings__ConexaoBanco
        public static IServiceCollection AddBancoDeDados(this IServiceCollection services, IConfiguration configuracao)
        {
            var connectionString = configuracao.GetConnectionString("ConexaoBanco");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string não configurada. Defina ConnectionStrings:ConexaoBanco " +
                    "(appsettings.Development.json) ou a variável ConnectionStrings__ConexaoBanco (produção).");
            }

            services.AddDbContext<AppDbContext>(opcoes => opcoes.UseNpgsql(connectionString));

            return services;
        }
    }
}
