using LUI.API.DTOs;

namespace LUI.API.Services
{
    // A conta do proprio usuario logado (perfil e senha)
    public interface IUsuarioService
    {
        Task<UsuarioSessaoDTO> AtualizarPerfil(int usuarioId, AtualizarPerfilDTO dto);
        Task<SessaoDTO> AlterarSenha(int usuarioId, AlterarSenhaDTO dto);
    }
}
