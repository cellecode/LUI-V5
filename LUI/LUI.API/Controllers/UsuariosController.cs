using System.Security.Claims;
using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // A conta do proprio usuario logado. Qualquer perfil pode usar.
    [Route("api/usuarios")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IPontuacaoService _pontuacaoService;

        public UsuariosController(IUsuarioService usuarioService, IPontuacaoService pontuacaoService)
        {
            _usuarioService = usuarioService;
            _pontuacaoService = pontuacaoService;
        }

        // GET /api/usuarios/me/estatisticas  { tarefasSemanais, pontuacao, conquistas }
        [HttpGet("me/estatisticas")]
        public async Task<IActionResult> Estatisticas() =>
            Ok(await _pontuacaoService.Estatisticas(User.ObterId(), User.FindFirstValue(NomesDeClaims.Perfil) ?? string.Empty));

        // PATCH /api/usuarios/me  { nome, foto }
        [HttpPatch("me")]
        public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarPerfilDTO dto) =>
            Ok(await _usuarioService.AtualizarPerfil(User.ObterId(), dto));

        // POST /api/usuarios/me/senha  { senhaAtual, novaSenha }
        // Devolve uma sessao nova, porque a troca revoga o token que fez o pedido.
        [HttpPost("me/senha")]
        [PermitirNoPrimeiroAcesso]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDTO dto) =>
            Ok(await _usuarioService.AlterarSenha(User.ObterId(), dto));
    }
}
