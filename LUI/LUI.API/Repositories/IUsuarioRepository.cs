using LUI.API.Models;

namespace LUI.API.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorId(int id);
        Task<Usuario?> BuscarPorMatricula(string matricula);

        // Funcionarios = todos os usuarios que nao sao administradores
        Task<List<Usuario>> ListarFuncionarios();

        // ignorarId serve para a edicao: o proprio usuario nao conta como duplicado
        Task<bool> ExisteMatricula(string matricula, int? ignorarId = null);
        Task<bool> ExisteCpf(string cpf, int? ignorarId = null);

        Task Adicionar(Usuario usuario);
        Task Salvar();                      // grava as alteracoes feitas numa entidade ja carregada

        // Motoristas que podem ser escalados (ativos), em ordem de nome.
        Task<List<Usuario>> ListarMotoristasAtivos();

        // Busca varios usuarios de uma vez (para conferir os condutores de uma escala).
        Task<List<Usuario>> BuscarPorIds(IEnumerable<int> ids);
    }
}
