using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IJornadaRepository
    {
        Task<Operacao?> BuscarOperacao(string id);
        Task<Operacao?> OperacaoAberta(int usuarioId);
        // Jornadas abertas e as concluidas a partir de 'concluidasDesdeUtc' (quadro do trafego).
        Task<List<Operacao>> ListarOperacoes(DateTime concluidasDesdeUtc);
        Task AdicionarOperacao(Operacao operacao);

        Task<Viagem?> BuscarViagem(string id);
        Task<Viagem?> ViagemDaOperacao(string operacaoId);
        Task<List<Viagem>> ListarViagens(int? usuarioId);
        Task AdicionarViagem(Viagem viagem);

        Task Salvar();
    }
}
