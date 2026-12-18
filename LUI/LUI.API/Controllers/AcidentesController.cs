using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Notificacoes de acidente para a administracao (atrasos nao aparecem aqui).
    [Route("api/acidentes")]
    [ApiController]
    [Authorize(Policy = Politicas.Administrador)]
    public class AcidentesController : ControllerBase
    {
        private readonly IAlertaService _service;

        public AcidentesController(IAlertaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.Acidentes());

        // PATCH /api/acidentes/{id}  { "ciente": true }
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> DefinirCiencia(int id, [FromBody] CienteDTO dto) =>
            Ok(await _service.DefinirCiencia(id, dto.Ciente));
    }
}
