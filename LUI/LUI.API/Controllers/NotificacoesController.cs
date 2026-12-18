using LUI.API.Seguranca;
using LUI.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Notificacoes do trafego: alertas de atraso e acidente enviados pelos motoristas.
    // Sao do setor (todos os agentes veem e marcam como lidas a mesma lista).
    [Route("api/notificacoes")]
    [ApiController]
    [Authorize(Policy = Politicas.AgenteTrafego)]
    public class NotificacoesController : ControllerBase
    {
        private readonly IAlertaService _service;

        public NotificacoesController(IAlertaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.Notificacoes());

        // POST /api/notificacoes/{id}/lida
        [HttpPost("{id:int}/lida")]
        public async Task<IActionResult> MarcarLida(int id)
        {
            await _service.MarcarLida(id);
            return NoContent();
        }

        // POST /api/notificacoes/lidas
        [HttpPost("lidas")]
        public async Task<IActionResult> MarcarTodas()
        {
            await _service.MarcarTodasLidas();
            return NoContent();
        }
    }
}
