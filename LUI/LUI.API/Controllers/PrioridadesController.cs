using System.Security.Claims;
using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // "Prioridades do gestor" no inicio do trafego. Sao as tarefas que o administrador envia
    // (/api/tarefas-administracao), entao status e canal ficam iguais nas duas telas.
    // O trafego define responsavel, status e "entregue via"; quem cria e o administrador.
    [Route("api/prioridades")]
    [ApiController]
    [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
    public class PrioridadesController : ControllerBase
    {
        private readonly ITarefaAdministracaoService _service;

        public PrioridadesController(ITarefaAdministracaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarComoPrioridades());

        // PATCH /api/prioridades/{id}  { "responsavel": "..." } | { "statusEnvio": "concluido" } | { "entregueVia": "email" }
        [HttpPatch("{id:int}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Alterar(int id, [FromBody] PrioridadeParcialDTO dto)
        {
            var perfil = User.FindFirstValue(NomesDeClaims.Perfil) ?? string.Empty;
            var nome = User.FindFirstValue(NomesDeClaims.Nome) ?? string.Empty;
            return Ok(await _service.AlterarComoPrioridade(id, dto, perfil, nome, User.ObterId()));
        }
    }
}
