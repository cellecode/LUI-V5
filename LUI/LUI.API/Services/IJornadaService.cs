using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IJornadaService
    {
        // Motorista
        Task<OperacaoDTO?> MinhaJornada(int usuarioId);
        Task<OperacaoDTO> Checkin(int usuarioId, NovaJornadaDTO dto);
        Task<OperacaoDTO> AtualizarProgresso(string id, int usuarioId, int progresso);
        Task<RespostaFinalizarDTO> Finalizar(string id, int usuarioId, FimJornadaDTO dto);
        Task<RespostaAlertaDTO> EnviarAlerta(int usuarioId, string tipo);
        Task<List<ViagemDTO>> MinhasViagens(int usuarioId);
        Task<ViagemDTO> MinhaViagem(string id, int usuarioId);

        // Trafego
        Task<List<OperacaoDTO>> ListarOperacoes();
        Task<OperacaoDTO> AtenderChamado(string id, int usuarioId, OperacaoParcialDTO dto);
        Task<List<ViagemDTO>> ListarViagens();
        Task<List<ViagemDTO>> ListarRequerimentos();
        Task<ViagemDTO> ObterViagem(string id);
    }
}
