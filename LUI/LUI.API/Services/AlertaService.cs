using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    // Alertas do motorista vistos pelo trafego (notificacoes) e pela administracao (acidentes).
    public class AlertaService : IAlertaService
    {
        private const int Limite = 200;
        private readonly IAlertaRepository _repository;

        public AlertaService(IAlertaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<NotificacaoDTO>> Notificacoes() =>
            (await _repository.Listar(null, Limite)).Select(ParaNotificacao).ToList();

        public async Task MarcarLida(int id)
        {
            var alerta = await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Notificação não encontrada.");
            if (alerta.LidaTrafego) return;
            alerta.LidaTrafego = true;
            await _repository.Salvar();
        }

        public Task MarcarTodasLidas() => _repository.MarcarTodasLidasTrafego();

        public async Task<List<AcidenteDTO>> Acidentes() =>
            (await _repository.Listar(AlertaOperacao.Acidente, Limite)).Select(ParaAcidente).ToList();

        public async Task<AcidenteDTO> DefinirCiencia(int id, bool ciente)
        {
            var alerta = await _repository.BuscarPorId(id);
            if (alerta == null || alerta.Tipo != AlertaOperacao.Acidente)
                throw new NaoEncontradoException("Acidente não encontrado.");
            alerta.CienteAdministracao = ciente;
            await _repository.Salvar();
            return ParaAcidente(alerta);
        }

        public static NotificacaoDTO ParaNotificacao(AlertaMotorista a)
        {
            var acidente = a.Tipo == AlertaOperacao.Acidente;
            var rota = string.IsNullOrWhiteSpace(a.Rota) ? string.Empty : $" na rota {a.Rota}";
            return new NotificacaoDTO
            {
                Id = a.Id.ToString(CultureInfo.InvariantCulture),
                Titulo = acidente ? $"Acidente informado · {a.Placa}" : $"Atraso informado · {a.Placa}",
                Descricao = acidente
                    ? $"{a.Motorista} informou um acidente{rota}. Entre em contato com o motorista."
                    : $"{a.Motorista} informou que vai atrasar{rota}.",
                Tipo = "alerta",
                Lida = a.LidaTrafego,
                CriadaEm = DateTime.SpecifyKind(a.CriadoEm, DateTimeKind.Utc),
                Link = "/operacoes"
            };
        }

        public static AcidenteDTO ParaAcidente(AlertaMotorista a) => new()
        {
            Id = a.Id.ToString(CultureInfo.InvariantCulture),
            Placa = a.Placa,
            Motorista = a.Motorista,
            Local = a.Rota,
            CriadoEm = DateTime.SpecifyKind(a.CriadoEm, DateTimeKind.Utc),
            Gravidade = null,
            Ciente = a.CienteAdministracao
        };
    }
}
