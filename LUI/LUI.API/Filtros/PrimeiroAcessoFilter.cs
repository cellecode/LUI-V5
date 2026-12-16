using LUI.API.Excecoes;
using LUI.API.Seguranca;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LUI.API.Filtros
{
    // Filtro global: enquanto o funcionario nao troca a senha provisoria, o token dele so
    // abre as rotas marcadas com [PermitirNoPrimeiroAcesso]. Qualquer outra volta 403.
    public class PrimeiroAcessoFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var precisaTrocar = context.HttpContext.User.HasClaim(NomesDeClaims.PrimeiroAcesso, "true");
            var liberada = context.ActionDescriptor.EndpointMetadata
                .OfType<PermitirNoPrimeiroAcessoAttribute>().Any();

            if (precisaTrocar && !liberada)
                throw new AcessoNegadoException("Defina uma nova senha para continuar.");

            await next();
        }
    }
}
