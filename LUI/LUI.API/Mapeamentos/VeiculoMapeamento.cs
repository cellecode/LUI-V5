using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class VeiculoMapeamento
    {
        public static VeiculoDTO ParaDto(this VeiculoManutencao v) => new()
        {
            Id = v.Id,
            Placa = v.Placa,
            Equipamento = v.Equipamento,
            Defeito = v.Defeito,
            Gravidade = v.Gravidade,
            Status = v.Status,
            RegistradoEm = v.RegistradoEm
        };
    }
}
