using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IFuncionarioService
    {
        Task<List<FuncionarioDTO>> Listar();
        Task<FuncionarioDTO> Obter(int id);
        Task<FuncionarioDTO> Cadastrar(NovoFuncionarioDTO dto);
        Task<FuncionarioDTO> Atualizar(int id, AtualizarFuncionarioDTO dto);
        Task<FuncionarioDTO> DefinirAtivo(int id, bool ativo);
        Task RedefinirAcesso(int id);
        Task Remover(int id);
    }
}
