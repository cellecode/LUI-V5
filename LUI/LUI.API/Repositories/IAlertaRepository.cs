using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IAlertaRepository
    {
        Task Adicionar(AlertaMotorista alerta);
        // Alertas mais recentes primeiro; 'tipo' nulo traz todos.
        Task<List<AlertaMotorista>> Listar(string? tipo, int limite);
        Task<AlertaMotorista?> BuscarPorId(int id);
        // Ultimo alerta do mesmo tipo para a jornada (evita duplicar reenvios feitos sem internet).
        Task<AlertaMotorista?> UltimoDaOperacao(string operacaoId, string tipo);
        Task MarcarTodasLidasTrafego();
        Task Salvar();
    }
}
