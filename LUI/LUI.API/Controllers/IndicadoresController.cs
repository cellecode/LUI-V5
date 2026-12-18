using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Indicadores da visao geral do gestor: so o administrador.
    [Route("api/indicadores")]
    [ApiController]
    [Authorize(Policy = Politicas.Administrador)]
    public class IndicadoresController : ControllerBase
    {
        private readonly IIndicadorService _service;

        public IndicadoresController(IIndicadorService service)
        {
            _service = service;
        }

        // GET /api/indicadores/produtividade: um item por mes, do mais antigo ao mais recente
        [HttpGet("produtividade")]
        public async Task<IActionResult> Produtividade() => Ok(await _service.Produtividade());
    }
}
