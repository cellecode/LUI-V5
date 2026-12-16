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
        Task Remover(Usuario usuario);
    }
}
