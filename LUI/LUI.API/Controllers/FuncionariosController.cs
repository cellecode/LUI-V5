using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Cadastro de funcionarios: so o administrador.
    [Route("api/funcionarios")]
    [ApiController]
    [Authorize(Policy = Politicas.Administrador)]
    public class FuncionariosController : ControllerBase
    {
        private readonly IFuncionarioService _service;

        public FuncionariosController(IFuncionarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.Listar());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obter(int id) => Ok(await _service.Obter(id));

        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] NovoFuncionarioDTO dto)
        {
            var criado = await _service.Cadastrar(dto);
            return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarFuncionarioDTO dto) =>
            Ok(await _service.Atualizar(id, dto));

        // PATCH /api/funcionarios/{id}  { "ativo": false }  libera ou bloqueia o acesso
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> DefinirAtivo(int id, [FromBody] AtivoDTO dto) =>
            Ok(await _service.DefinirAtivo(id, dto.Ativo));

        // O administrador nao define senha: so devolve o funcionario ao primeiro acesso.
        [HttpPost("{id:int}/redefinir-acesso")]
        public async Task<IActionResult> RedefinirAcesso(int id)
        {
            await _service.RedefinirAcesso(id);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remover(int id)
        {
            await _service.Remover(id);
            return NoContent();
        }
    }
}
