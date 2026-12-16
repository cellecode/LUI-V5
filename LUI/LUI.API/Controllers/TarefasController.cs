using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Tarefas do dia. Le: trafego e administrador. Escreve: so o agente de trafego.
    [Route("api/tarefas")]
    [ApiController]
    [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefaService _service;

        public TarefasController(ITarefaService service)
        {
            _service = service;
        }

        // GET /api/tarefas?status=pendente
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] string? status) =>
            Ok(await _service.Listar(status));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter(int id) => Ok(await _service.Obter(id));

        [HttpPost]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Criar([FromBody] TarefaEntradaDTO dto)
        {
            var criada = await _service.Criar(dto);
            return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] TarefaEntradaDTO dto) =>
            Ok(await _service.Atualizar(id, dto));

        // PATCH /api/tarefas/{id}  { "status": "progresso" }  ou  { "titulo": "..." }: so o que mudou
        [HttpPatch("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Alterar(int id, [FromBody] TarefaParcialDTO dto) =>
            Ok(await _service.Alterar(id, dto, User.ObterId()));

        [HttpDelete("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Remover(int id)
        {
            await _service.Remover(id);
            return NoContent();
        }
    }
}
