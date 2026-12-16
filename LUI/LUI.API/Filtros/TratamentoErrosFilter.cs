using LUI.API.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LUI.API.Filtros
{
    // Filtro global: transforma as excecoes dos Services em respostas HTTP padronizadas,
    // sempre no formato { "mensagem": "..." } que o front le.
    public class TratamentoErrosFilter : IExceptionFilter
    {
        private readonly ILogger<TratamentoErrosFilter> _logger;

        public TratamentoErrosFilter(ILogger<TratamentoErrosFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;

            context.Result = ex switch
            {
                NaoEncontradoException => new NotFoundObjectResult(new { mensagem = ex.Message }),
                RegraNegocioException => new BadRequestObjectResult(new { mensagem = ex.Message }),
                UnauthorizedAccessException => new UnauthorizedObjectResult(new { mensagem = ex.Message }),
                AcessoNegadoException => new ObjectResult(new { mensagem = ex.Message }) { StatusCode = 403 },
                ConflitoException => new ConflictObjectResult(new { mensagem = ex.Message }),
                _ => new ObjectResult(new { mensagem = "Erro interno no servidor." }) { StatusCode = 500 }
            };

            // So o erro 500 vai para o log. O log nunca recebe senha, CPF ou token.
            if (context.Result is ObjectResult { StatusCode: 500 })
                _logger.LogError(ex, "Erro nao tratado");

            context.ExceptionHandled = true;
        }
    }
}
