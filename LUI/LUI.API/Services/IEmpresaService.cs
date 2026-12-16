using LUI.API.DTOs;

namespace LUI.API.Services
{
    public interface IEmpresaService
    {
        Task<EmpresaDTO> Obter();
        Task<EmpresaDTO> Alterar(EmpresaParcialDTO dto);
    }
}
