using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class EmpresaMapeamento
    {
        public static EmpresaDTO ParaDto(this Empresa? e) => e == null ? new EmpresaDTO() : new()
        {
            Nome = e.Nome,
            Cnpj = e.Cnpj,
            Logo = e.Logo,
            Endereco = e.Endereco,
            Telefone = e.Telefone,
            Email = e.Email
        };
    }
}
