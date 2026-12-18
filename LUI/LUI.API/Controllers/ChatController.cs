using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Chat motorista ↔ trafego. O trafego ve todas as conversas (equipe compartilhada);
    // o motorista so a dele.
    [Route("api")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _service;

        public ChatController(IChatService service)
        {
            _service = service;
        }

        // ─── Trafego ───

        [HttpGet("conversas")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarConversas());

        // POST /api/conversas { matricula?, motorista? }: abre a conversa com o motorista
        [HttpPost("conversas")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Abrir([FromBody] AbrirConversaDTO dto) =>
            Ok(await _service.AbrirConversa(dto));

        [HttpGet("conversas/{id}/mensagens")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Mensagens(string id) => Ok(await _service.MensagensDaConversa(id));

        [HttpPost("conversas/{id}/mensagens")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> Enviar(string id, [FromBody] NovaMensagemDTO dto) =>
            Ok(await _service.EnviarDoTrafego(id, User.ObterId(), dto.Texto));

        [HttpPost("conversas/{id}/lida")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> MarcarLida(string id)
        {
            await _service.MarcarLidaTrafego(id);
            return NoContent();
        }

        // ─── Motorista ───

        [HttpGet("minha-conversa/mensagens")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> MinhasMensagens() => Ok(await _service.MinhasMensagens(User.ObterId()));

        [HttpPost("minha-conversa/mensagens")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> EnviarMinha([FromBody] NovaMensagemDTO dto) =>
            Ok(await _service.EnviarDoMotorista(User.ObterId(), dto.Texto));
    }
}
