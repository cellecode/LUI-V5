using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _repository;
        private readonly ISenhaService _senhaService;
        private readonly ITokenService _tokenService;

        public AuthService(IUsuarioRepository repository, ISenhaService senhaService, ITokenService tokenService)
        {
            _repository = repository;
            _senhaService = senhaService;
            _tokenService = tokenService;
        }

        public async Task<SessaoDTO> Login(LoginDTO dto)
        {
            // A mesma mensagem para "matricula nao existe" e "senha errada":
            // quem tenta invadir nao descobre quais matriculas existem.
            var usuario = await _repository.BuscarPorMatricula(dto.Matricula.Trim())
                ?? throw new UnauthorizedAccessException("Matrícula ou senha inválidos.");

            if (!_senhaService.Confere(usuario, dto.Senha))
                throw new UnauthorizedAccessException("Matrícula ou senha inválidos.");

            // Confere o acesso so depois da senha, para nao revelar o estado da conta a estranhos.
            if (!usuario.Ativo)
                throw new AcessoNegadoException("Acesso desativado. Procure o administrador.");

            return _tokenService.CriarSessao(usuario);
        }

        public async Task<UsuarioSessaoDTO> Me(int usuarioId)
        {
            var usuario = await _repository.BuscarPorId(usuarioId)
                ?? throw new NaoEncontradoException("Usuário não encontrado.");

            return usuario.ParaSessaoDto();
        }
    }
}
