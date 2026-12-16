using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Frota em manutencao. Le: trafego e administrador. Escreve: so o agente de trafego.
    // (A politica da classe e a do metodo se somam: ambas precisam passar.)
    [Route("api/frota")]
    [ApiController]
    [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
    public class FrotaController : ControllerBase
    {
        private readonly IFrotaService _service;

        public FrotaController(IFrotaService service)
        {
            _service = service;
        }

        // GET /api/frota?busca=ABC&gravidade=grave&status=pendente
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? busca, [FromQuery] string? gravidade, [FromQuery] string? status) =>
            Ok(await _service.Listar(busca, gravidade, status));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter(int id) => Ok(await _service.Obter(id));

        [HttpPost]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Registrar([FromBody] VeiculoEntradaDTO dto)
        {
            var criado = await _service.Registrar(dto);
            return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] VeiculoEntradaDTO dto) =>
            Ok(await _service.Atualizar(id, dto));

        // PATCH /api/frota/{id}  { "status": "analise" }  ou  { "defeito": "..." }: so o que mudou
        [HttpPatch("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Alterar(int id, [FromBody] VeiculoParcialDTO dto) =>
            Ok(await _service.Alterar(id, dto));

        [HttpDelete("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Remover(int id)
        {
            await _service.Remover(id);
            return NoContent();
        }
    }
}
