using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Horas extras por mes e por setor: so o administrador.
    [Route("api/horas-extras")]
    [ApiController]
    [Authorize(Policy = Politicas.Administrador)]
    public class HorasExtrasController : ControllerBase
    {
        private readonly IIndicadorService _service;

        public HorasExtrasController(IIndicadorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarHorasExtras());

        [HttpGet("{mes}")]
        public async Task<IActionResult> Obter(string mes) => Ok(await _service.ObterHorasExtras(mes));

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] HorasExtrasCriacaoDTO dto)
        {
            var criado = await _service.CriarHorasExtras(dto);
            return CreatedAtAction(nameof(Obter), new { mes = criado.Mes }, criado);
        }

        [HttpPut("{mes}")]
        public async Task<IActionResult> Salvar(string mes, [FromBody] HorasExtrasEntradaDTO dto) =>
            Ok(await _service.SalvarHorasExtras(mes, dto));

        [HttpDelete("{mes}")]
        public async Task<IActionResult> Remover(string mes)
        {
            await _service.RemoverHorasExtras(mes);
            return NoContent();
        }
    }
}
