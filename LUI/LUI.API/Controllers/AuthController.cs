using LUI.API.Configuracao;
using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LUI.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [Authorize]   // tudo exige login, a menos que o metodo diga [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST /api/auth/login  (publico)
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting(LimiteLoginExtensions.Politica)]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto) =>
            Ok(await _authService.Login(dto));

        // GET /api/auth/me
        [HttpGet("me")]
        [PermitirNoPrimeiroAcesso]
        public async Task<IActionResult> Me() =>
            Ok(await _authService.Me(User.ObterId()));

        // POST /api/auth/logout
        // O token e "sem estado": por enquanto so o front descarta a sessao.
        [HttpPost("logout")]
        [PermitirNoPrimeiroAcesso]
        public IActionResult Logout() => NoContent();
    }
}
