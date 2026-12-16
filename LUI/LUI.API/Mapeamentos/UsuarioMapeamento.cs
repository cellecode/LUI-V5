using LUI.API.DTOs;
using LUI.API.Models;
using LUI.API.Utilitarios;

namespace LUI.API.Mapeamentos
{
    // Converte entidade -> DTO num lugar so. Os Services e Controllers nao montam DTO na mao.
    public static class UsuarioMapeamento
    {
        public static UsuarioSessaoDTO ParaSessaoDto(this Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Matricula = u.Matricula,
            Perfil = u.Perfil,
            Cargo = u.Cargo,
            Foto = u.FotoUrl,
            Nivel = u.Xp / RegrasPontos.XpPorNivel + 1,
            Xp = u.Xp % RegrasPontos.XpPorNivel,
            XpProximoNivel = RegrasPontos.XpPorNivel,
            PrimeiroAcesso = u.PrimeiroAcesso
        };

        public static FuncionarioDTO ParaFuncionarioDto(this Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Matricula = u.Matricula,
            Cpf = Cpf.Mascarar(u.Cpf),
            Setor = u.Perfil,
            Ativo = u.Ativo
        };
    }
}
