using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class EscalaServiceTests
    {
        private readonly EscalaRepositoryFalso _repositorio = new();
        private readonly EscalaService _service;

        public EscalaServiceTests()
        {
            _service = new EscalaService(_repositorio);
        }

        private static LinhaEscalaDTO Linha(string condutor, string placa) => new()
        {
            Fiscal = "",
            Condutor = condutor,
            Placa = placa,
            TipoVeiculo = "Truck 12t",
            Setor = "pituba",
            Destinacao = "aterro sanitario",
            Saida = "06:00",
            Chegada = "12:00",
            Peso1 = 85,
            Peso2 = null
        };

        private static EscalaEntradaDTO Entrada(string status, params LinhaEscalaDTO[] linhas) => new()
        {
            Data = "2026-12-16",
            Turno = TurnoEscala.Vespertino,
            Status = status,
            Linhas = linhas.ToList()
        };

        [Fact]
        public async Task Publica_ignorando_linhas_vazias_e_mantendo_a_ordem()
        {
            var e = await _service.Criar(Entrada(StatusEscala.Publicada,
                Linha("josenildo", "abc-3134"), Linha("", ""), Linha("jocelino", "ADS4134")));

            Assert.Equal(StatusEscala.Publicada, e.Status);
            Assert.NotNull(e.PublicadaEm);
            Assert.Equal(new[] { "josenildo", "jocelino" }, e.Linhas.Select(l => l.Condutor));
            Assert.Equal("ABC-3134", e.Linhas[0].Placa);
        }

        [Fact]
        public async Task Recusa_placa_invalida_e_publicar_linha_sem_condutor()
        {
            var placaRuim = await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Entrada(StatusEscala.Publicada, Linha("Josimar", "TXO-036"))));
            Assert.Contains("Linha 1", placaRuim.Message);

            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Entrada(StatusEscala.Publicada, Linha("", "ABC1D23"))));
        }

        [Fact]
        public async Task Rascunho_aceita_linha_incompleta_e_motorista_nao_ve_rascunho()
        {
            var rascunho = await _service.Criar(Entrada(StatusEscala.Rascunho, Linha("", "ABC1D23")));
            await _service.Criar(Entrada(StatusEscala.Publicada, Linha("Josimar", "TXO0360")));

            Assert.Single(await _service.Listar(Perfis.Motorista));
            Assert.Equal(2, (await _service.Listar(Perfis.AgenteTrafego)).Count);
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.Obter(rascunho.Id, Perfis.Motorista));
        }

        [Fact]
        public async Task Atualizar_substitui_as_linhas()
        {
            var e = await _service.Criar(Entrada(StatusEscala.Rascunho, Linha("a", "ABC1234"), Linha("b", "ABC1235")));

            var nova = await _service.Atualizar(e.Id, Entrada(StatusEscala.Publicada, Linha("c", "XYZ9876")));

            Assert.Equal("c", Assert.Single(nova.Linhas).Condutor);
        }
    }
}
