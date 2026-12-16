using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IAuthService
    {
        Task<SessaoDTO> Login(LoginDTO dto);
        Task<UsuarioSessaoDTO> Me(int usuarioId);
    }
}
