using LUI.API.DTOs;
using LUI.API.Seguranca;
using LUI.API.Services;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LUI.API.Controllers
{
    // Jornada do motorista (check-in, coleta, fim, alertas) e o acompanhamento pelo trafego
    // (operacoes e historico de viagens).
    [Route("api")]
    [ApiController]
    [Authorize]
    public class JornadasController : ControllerBase
    {
        private readonly IJornadaService _service;

        public JornadasController(IJornadaService service)
        {
            _service = service;
        }

        // ─── Motorista ───

        // GET /api/minha-jornada: a jornada aberta, ou vazio (204) se nao houver
        [HttpGet("minha-jornada")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> MinhaJornada()
        {
            var operacao = await _service.MinhaJornada(User.ObterId());
            return operacao == null ? NoContent() : Ok(operacao);
        }

        // POST /api/jornadas: check-in com os dados da escala publicada
        [HttpPost("jornadas")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> Checkin([FromBody] NovaJornadaDTO dto) =>
            Ok(await _service.Checkin(User.ObterId(), dto));

        // PATCH /api/jornadas/{id}  { progresso }
        [HttpPatch("jornadas/{id}")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> Progresso(string id, [FromBody] ProgressoJornadaDTO dto) =>
            Ok(await _service.AtualizarProgresso(id, User.ObterId(), dto.Progresso));

        // POST /api/jornadas/{id}/finalizar: vira viagem no historico e da os pontos (defeitos vao para Requerimentos)
        [HttpPost("jornadas/{id}/finalizar")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> Finalizar(string id, [FromBody] FimJornadaDTO dto) =>
            Ok(await _service.Finalizar(id, User.ObterId(), dto));

        // POST /api/alertas  { tipo: "atraso" | "acidente" }
        [HttpPost("alertas")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> Alerta([FromBody] AlertaDTO dto) =>
            Ok(await _service.EnviarAlerta(User.ObterId(), dto.Tipo));

        [HttpGet("minhas-viagens")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> MinhasViagens() => Ok(await _service.MinhasViagens(User.ObterId()));

        [HttpGet("minhas-viagens/{id}")]
        [Authorize(Policy = Politicas.Motorista)]
        public async Task<IActionResult> MinhaViagem(string id) => Ok(await _service.MinhaViagem(id, User.ObterId()));

        // ─── Trafego ───

        // GET /api/operacoes: jornadas abertas e as concluidas hoje
        [HttpGet("operacoes")]
        [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
        public async Task<IActionResult> Operacoes() => Ok(await _service.ListarOperacoes());

        // PATCH /api/operacoes/{id}  { alerta: null }: chamado atendido
        [HttpPatch("operacoes/{id}")]
        [Authorize(Policy = Politicas.AgenteTrafego)]
        public async Task<IActionResult> AtenderChamado(string id, [FromBody] OperacaoParcialDTO dto) =>
            Ok(await _service.AtenderChamado(id, User.ObterId(), dto));

        [HttpGet("viagens")]
        [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
        public async Task<IActionResult> Viagens() => Ok(await _service.ListarViagens());

        // GET /api/requerimentos-manutencao: viagens com defeito apontado pelo motorista (lista para baixar em PDF)
        [HttpGet("requerimentos-manutencao")]
        [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
        public async Task<IActionResult> Requerimentos() => Ok(await _service.ListarRequerimentos());

        [HttpGet("viagens/{id}")]
        [Authorize(Policy = Politicas.TrafegoOuAdministrador)]
        public async Task<IActionResult> Viagem(string id) => Ok(await _service.ObterViagem(id));
    }
}
