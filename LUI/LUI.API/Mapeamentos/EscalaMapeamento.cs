using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class EscalaMapeamento
    {
        public static EscalaDTO ParaDto(this Escala e) => new()
        {
            Id = e.Id,
            Data = e.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Turno = e.Turno,
            Status = e.Status,
            CriadaEm = e.CriadaEm,
            PublicadaEm = e.PublicadaEm,
            Linhas = e.Linhas.OrderBy(l => l.Ordem).Select(l => new LinhaEscalaDTO
            {
                Fiscal = l.Fiscal,
                CondutorId = l.CondutorId,
                // Nome atual do cadastro: se o motorista mudar de nome, a escala acompanha.
                Condutor = l.CondutorUsuario?.Nome ?? l.Condutor,
                Placa = l.Placa,
                TipoVeiculo = l.TipoVeiculo,
                Setor = l.Setor,
                Destinacao = l.Destinacao,
                Saida = l.Saida,
                Chegada = l.Chegada,
                Peso1 = l.Peso1,
                Peso2 = l.Peso2
            }).ToList()
        };
    }
}
