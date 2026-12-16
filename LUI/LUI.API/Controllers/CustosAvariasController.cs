using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Avarias e custo de manutencao por mes: so o administrador.
    [Route("api/custos-avarias")]
    [ApiController]
    [Authorize(Policy = Politicas.Administrador)]
    public class CustosAvariasController : ControllerBase
    {
        private readonly IIndicadorService _service;

        public CustosAvariasController(IIndicadorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarCustos());

        [HttpGet("{mes}")]
        public async Task<IActionResult> Obter(string mes) => Ok(await _service.ObterCusto(mes));

        // POST cria um mes novo (409 se ja existir)
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CustoCriacaoDTO dto)
        {
            var criado = await _service.CriarCusto(dto);
            return CreatedAtAction(nameof(Obter), new { mes = criado.Mes }, criado);
        }

        // PUT cria ou substitui o mes (e o que o front usa ao salvar)
        [HttpPut("{mes}")]
        public async Task<IActionResult> Salvar(string mes, [FromBody] CustoEntradaDTO dto) =>
            Ok(await _service.SalvarCusto(mes, dto));

        [HttpDelete("{mes}")]
        public async Task<IActionResult> Remover(string mes)
        {
            await _service.RemoverCusto(mes);
            return NoContent();
        }
    }
}
