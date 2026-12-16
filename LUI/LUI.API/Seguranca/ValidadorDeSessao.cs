using LUI.API.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace LUI.API.Seguranca
{
    // Roda em TODA requisicao autenticada, depois de a assinatura do token ser aprovada.
    // Garante que o usuario ainda existe, continua ativo e que o token nao foi revogado
    // (troca de senha, redefinicao ou desativacao aumentam Usuario.VersaoToken).
    public static class ValidadorDeSessao
    {
        public static async Task Validar(TokenValidatedContext contexto)
        {
            var principal = contexto.Principal;
            var idTexto = principal?.FindFirst(NomesDeClaims.Id)?.Value;
            var versaoTexto = principal?.FindFirst(NomesDeClaims.VersaoToken)?.Value;

            if (!int.TryParse(idTexto, out var id) || !int.TryParse(versaoTexto, out var versao))
            {
                contexto.Fail("Token sem os dados esperados.");
                return;
            }

            var repositorio = contexto.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
            var usuario = await repositorio.BuscarPorId(id);

            if (usuario == null || !usuario.Ativo || usuario.VersaoToken != versao)
                contexto.Fail("Sessão encerrada.");   // o front recebe 401 e volta para o login
        }
    }
}
