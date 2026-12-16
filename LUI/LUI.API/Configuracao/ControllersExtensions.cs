using System.Text.Json.Serialization;
using LUI.API.Filtros;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Configuracao
{
    public static class ControllersExtensions
    {
        // Controllers + filtros globais + formato de erro de validacao { mensagem }.
        public static IServiceCollection AddControllersDoLui(this IServiceCollection services)
        {
            services
                .AddControllers(opcoes =>
                {
                    // Ordem de execucao: primeiro bloqueia quem ainda esta com a senha provisoria,
                    // e qualquer excecao que subir e transformada em resposta HTTP pelo TratamentoErrosFilter.
                    opcoes.Filters.Add<PrimeiroAcessoFilter>();
                    opcoes.Filters.Add<TratamentoErrosFilter>();
                })
                .AddJsonOptions(opcoes =>
                {
                    // JSON em camelCase (padrao do ASP.NET), igual ao que o Angular espera.
                    opcoes.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                })
                .ConfigureApiBehaviorOptions(opcoes =>
                {
                    // Quando um DTO falha nas DataAnnotations, devolve { mensagem } com o primeiro erro.
                    opcoes.InvalidModelStateResponseFactory = contexto =>
                    {
                        var mensagem = contexto.ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? "Dados inválidos.";
                        return new BadRequestObjectResult(new { mensagem });
                    };
                });

            return services;
        }
    }
}
