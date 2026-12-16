using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface ITarefaAdministracaoService
    {
        Task<List<TarefaAdministracaoDTO>> Listar();
        Task<TarefaAdministracaoDTO> Obter(int id);
        Task<TarefaAdministracaoDTO> Criar(NovaTarefaAdministracaoDTO dto);
        Task<TarefaAdministracaoDTO> Alterar(int id, TarefaAdministracaoParcialDTO dto, string perfil, string nomeUsuario, int usuarioId);

        // Mesmas tarefas vistas como "Prioridades do gestor" (/api/prioridades)
        Task<List<PrioridadeDTO>> ListarComoPrioridades();
        Task<PrioridadeDTO> AlterarComoPrioridade(int id, PrioridadeParcialDTO dto, string perfil, string nomeUsuario, int usuarioId);
    }
}
