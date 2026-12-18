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
        // Viagens com defeito no checklist ou requerimento de manutencao (sem as fotos).
        Task<List<Viagem>> ListarRequerimentos();
        // So os campos usados nos indicadores do gestor (inicio, fim, placa e peso).
        Task<List<Viagem>> ResumoViagens();
        Task AdicionarViagem(Viagem viagem);

        Task Salvar();
    }
}
