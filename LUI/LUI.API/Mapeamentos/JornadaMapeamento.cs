using System.Text.Json;
using LUI.API.DTOs;
using LUI.API.Models;

namespace LUI.API.Mapeamentos
{
    public static class JornadaMapeamento
    {
        // Mesmo formato do JSON da API (camelCase), para as partes guardadas em JSON na viagem.
        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public static OperacaoDTO ParaDto(this Operacao o) => new()
        {
            Id = o.Id,
            Placa = o.Placa,
            TipoVeiculo = o.TipoVeiculo,
            Motorista = o.Motorista,
            Rota = o.Rota,
            Horario = o.Horario,
            Status = o.Status,
            Alerta = o.Alerta,
            Progresso = o.Progresso,
            MatriculaMotorista = o.MatriculaMotorista,
            IniciadaEm = Utc(o.IniciadaEm),
            HorarioRetorno = o.HorarioRetorno,
            AlertaEm = o.AlertaEm.HasValue ? Utc(o.AlertaEm.Value) : null,
            PontosColeta = Ler<List<PontoColetaDTO>>(o.PontosColetaJson) ?? new()
        };

        public static ViagemDTO ParaDto(this Viagem v) => new()
        {
            Id = v.Id,
            Motorista = v.Motorista,
            MatriculaMotorista = v.MatriculaMotorista,
            Placa = v.Placa,
            TipoVeiculo = v.TipoVeiculo,
            Local = v.Local,
            Rota = v.Rota,
            Inicio = Utc(v.Inicio),
            Fim = Utc(v.Fim),
            DistanciaKm = v.DistanciaKm,
            PesoColetadoKg = v.PesoColetadoKg,
            Observacoes = v.Observacoes,
            Checklist = Ler<List<SecaoChecklistDTO>>(v.ChecklistJson) ?? new(),
            ChecklistEnviadoEm = Utc(v.ChecklistEnviadoEm),
            ObservacoesChecklist = Ler<List<ObservacaoChecklistDTO>>(v.ObservacoesChecklistJson) ?? new(),
            PontosRanking = v.PontosRanking,
            RequerimentoManutencao = v.RequerimentoJson == null ? null : Ler<RequerimentoManutencaoDTO>(v.RequerimentoJson),
            Agentes = Ler<List<string>>(v.AgentesJson) ?? new(),
            Fotos = Ler<List<FotoViagemDTO>>(v.FotosJson) ?? new()
        };

        public static T? Ler<T>(string? json) =>
            string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, Json);
        public static string Escrever<T>(T valor) => JsonSerializer.Serialize(valor, Json);

        // O banco devolve DateTime sem fuso; tudo e guardado em UTC.
        private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
    }
}
