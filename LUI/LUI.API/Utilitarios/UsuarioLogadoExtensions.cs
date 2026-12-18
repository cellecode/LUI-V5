using System.Globalization;
using System.Security.Claims;
using LUI.API.Seguranca;

namespace LUI.API.Utilitarios
{
    // Le o usuario do token sem espalhar FindFirst pelos controllers.
    public static class UsuarioLogadoExtensions
    {
        public static int ObterId(this ClaimsPrincipal usuario) =>
            int.Parse(usuario.FindFirstValue(NomesDeClaims.Id)!, CultureInfo.InvariantCulture);
    }
}
