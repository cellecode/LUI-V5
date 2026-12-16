using System.Security.Claims;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // "Melhores do mes". Cada perfil ve o ranking do proprio setor; o administrador ve os dois.
    [Route("api/ranking")]
    [ApiController]
    [Authorize]
    public class RankingController : ControllerBase
    {
        private readonly IPontuacaoService _service;

        public RankingController(IPontuacaoService service)
        {
            _service = service;
        }

        // GET /api/ranking/motoristas  ou  /api/ranking/trafego
        [HttpGet("{setor}")]
        public async Task<IActionResult> Obter(string setor) =>
            Ok(await _service.Ranking(setor, User.ObterId(), User.FindFirstValue(NomesDeClaims.Perfil) ?? string.Empty));
    }
}
