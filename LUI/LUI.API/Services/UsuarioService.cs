using LUI.API.Armazenamento;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly ISenhaService _senhaService;
        private readonly ITokenService _tokenService;
        private readonly IArmazenamentoImagens _imagens;

        public UsuarioService(IUsuarioRepository repository, ISenhaService senhaService, ITokenService tokenService,
            IArmazenamentoImagens imagens)
        {
            _imagens = imagens;
            _repository = repository;
            _senhaService = senhaService;
            _tokenService = tokenService;
        }

        public async Task<UsuarioSessaoDTO> AtualizarPerfil(int usuarioId, AtualizarPerfilDTO dto)
        {
            var usuario = await BuscarUsuario(usuarioId);

            // Aplica so o que veio: salvar o nome nao pode apagar a foto, e vice-versa.
            if (dto.Nome != null)
            {
                // Motorista e trafego nao mudam o proprio nome: ele vem do cadastro feito pela administracao.
                if (usuario.Perfil != Perfis.Administrador)
                    throw new RegraNegocioException("O nome só pode ser alterado pela administração.");
                if (string.IsNullOrWhiteSpace(dto.Nome))
                    throw new RegraNegocioException("O nome é obrigatório.");
                usuario.Nome = dto.Nome.Trim();
            }

            string? fotoAntiga = null;
            if (dto.FotoInformada)
            {
                // So imagem enviada pelo proprio app (data URL), igual ao logo da empresa:
                // um link externo apareceria para todos no ranking.
                if (!string.IsNullOrWhiteSpace(dto.Foto) && !ImagemDataUrl.EhDataUrl(dto.Foto))
                    throw new RegraNegocioException("A foto precisa ser uma imagem enviada pelo app.");

                // A imagem vai para o armazenamento; o banco guarda so a URL.
                fotoAntiga = usuario.FotoUrl;
                usuario.FotoUrl = string.IsNullOrWhiteSpace(dto.Foto)
                    ? null
                    : await _imagens.Guardar(dto.Foto, $"perfis/{usuario.Id}", "foto");
            }

            await _repository.Salvar();

            // So apaga a foto antiga depois que a nova foi salva.
            if (dto.FotoInformada) await _imagens.Remover(fotoAntiga);
            return usuario.ParaSessaoDto();
        }

        public async Task<SessaoDTO> AlterarSenha(int usuarioId, AlterarSenhaDTO dto)
        {
            var usuario = await BuscarUsuario(usuarioId);

            // 400 (e nao 401): um 401 faria o front encerrar a sessao so porque a pessoa errou a senha atual.
            if (!_senhaService.Confere(usuario, dto.SenhaAtual))
                throw new RegraNegocioException("A senha atual está incorreta.");

            if (dto.NovaSenha == dto.SenhaAtual)
                throw new RegraNegocioException("A nova senha deve ser diferente da atual.");

            // O CPF era a senha provisoria: seria a primeira coisa que alguem tentaria.
            if (!string.IsNullOrEmpty(usuario.Cpf) && Cpf.SomenteDigitos(dto.NovaSenha) == usuario.Cpf)
                throw new RegraNegocioException("A nova senha não pode ser o seu CPF.");

            // O texto digitado e usado exatamente como veio (sem Trim, sem troca de caracteres).
            usuario.SenhaHash = _senhaService.GerarHash(usuario, dto.NovaSenha);
            usuario.PrimeiroAcesso = false;
            usuario.VersaoToken++;            // revoga todos os tokens emitidos antes da troca

            await _repository.Salvar();

            // Devolve uma sessao nova: a antiga acabou de ser revogada.
            return _tokenService.CriarSessao(usuario);
        }

        private async Task<Usuario> BuscarUsuario(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Usuário não encontrado.");
    }
}
