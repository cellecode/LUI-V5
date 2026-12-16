using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Services
{
    public interface ITokenService
    {
        // Monta a sessao { token, expiraEm, usuario } que o front guarda.
        SessaoDTO CriarSessao(Usuario usuario);
    }
}
