using System.Security.Claims;
using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Escalas operacionais. Le: todos (o motorista so ve as publicadas). Escreve: so o agente de trafego.
    [Route("api/escalas")]
    [ApiController]
    [Authorize]
    public class EscalasController : ControllerBase
    {
        private readonly IEscalaService _service;

        public EscalasController(IEscalaService service)
        {
            _service = service;
        }

        private string Perfil => User.FindFirstValue(NomesDeClaims.Perfil) ?? string.Empty;

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.Listar(Perfil));

        // Motoristas ativos para o campo "Condutor" do formulario da escala.
        [HttpGet("condutores")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> ListarCondutores() => Ok(await _service.ListarCondutores());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter(int id) => Ok(await _service.Obter(id, Perfil));

        [HttpPost]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Criar([FromBody] EscalaEntradaDTO dto)
        {
            var criada = await _service.Criar(dto);
            return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] EscalaEntradaDTO dto) =>
            Ok(await _service.Atualizar(id, dto));

        [HttpDelete("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Remover(int id)
        {
            await _service.Remover(id);
            return NoContent();
        }
    }
}
