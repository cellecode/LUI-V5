using System.Security.Claims;
using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Tarefas entre administracao e trafego. Le: trafego e administrador.
    // Cria: so o administrador. PATCH: administrador muda prioridade; trafego muda status e canal.
    [Route("api/tarefas-administracao")]
    [ApiController]
    [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
    public class TarefasAdministracaoController : ControllerBase
    {
        private readonly ITarefaAdministracaoService _service;

        public TarefasAdministracaoController(ITarefaAdministracaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.Listar());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter(int id) => Ok(await _service.Obter(id));

        [HttpPost]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Criar([FromBody] NovaTarefaAdministracaoDTO dto)
        {
            var criada = await _service.Criar(dto);
            return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
        }

        // PATCH /api/tarefas-administracao/{id}  { "prioridade": "Urgente" }  ou  { "status": "Em andamento", "enviadoVia": "email" }
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> Alterar(int id, [FromBody] TarefaAdministracaoParcialDTO dto)
        {
            var perfil = User.FindFirstValue(NomesDeClaims.Perfil) ?? string.Empty;
            var nome = User.FindFirstValue(NomesDeClaims.Nome) ?? string.Empty;
            return Ok(await _service.Alterar(id, dto, perfil, nome, User.ObterId()));
        }
    }
}
