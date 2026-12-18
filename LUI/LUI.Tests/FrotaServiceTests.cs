using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class FrotaServiceTests
    {
        private readonly VeiculoRepositoryFalso _repositorio = new();
        private readonly FrotaService _service;

        public FrotaServiceTests()
        {
            _service = new FrotaService(_repositorio);
        }

        private static VeiculoEntradaDTO Entrada(string placa) => new()
        {
            Placa = placa,
            Equipamento = "Caminhao compactador",
            Defeito = "Freio com ruido",
            RegistradoEm = "2026-03-15"
        };

        [Fact]
        public async Task Registrar_cria_o_veiculo_parado_com_placa_normalizada()
        {
            var criado = await _service.Registrar(Entrada("abc-1234"));

            Assert.Equal("ABC1234", criado.Placa);
            Assert.Equal(StatusManutencao.Parado, criado.Status);
        }

        [Fact]
        public async Task Registrar_recusa_segunda_ocorrencia_aberta_da_mesma_placa()
        {
            await _service.Registrar(Entrada("ABC1234"));

            await Assert.ThrowsAsync<ConflitoException>(() => _service.Registrar(Entrada("abc-1234")));
        }

        [Fact]
        public async Task Registrar_aceita_nova_ocorrencia_depois_que_a_anterior_foi_resolvida()
        {
            var primeira = await _service.Registrar(Entrada("ABC1234"));
            await _service.MudarStatus(primeira.Id, StatusManutencao.Resolvido);

            var segunda = await _service.Registrar(Entrada("ABC1234"));

            Assert.NotEqual(primeira.Id, segunda.Id);
        }

        [Fact]
        public async Task Reabrir_ocorrencia_resolvida_e_recusado_se_a_placa_ja_tem_outra_aberta()
        {
            var antiga = await _service.Registrar(Entrada("ABC1234"));
            await _service.MudarStatus(antiga.Id, StatusManutencao.Resolvido);
            await _service.Registrar(Entrada("ABC1234"));   // nova aberta

            await Assert.ThrowsAsync<ConflitoException>(
                () => _service.MudarStatus(antiga.Id, StatusManutencao.Manutencao));
        }

        [Fact]
        public async Task Obter_de_id_inexistente_lanca_nao_encontrado() =>
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.Obter(999));

        [Fact]
        public async Task Listar_com_status_inventado_lanca_regra_de_negocio() =>
            await Assert.ThrowsAsync<RegraNegocioException>(() => _service.Listar(null, "pendente"));

        [Fact]
        public async Task Alterar_so_com_status_muda_apenas_o_status()
        {
            var criado = await _service.Registrar(Entrada("ABC1234"));

            var alterado = await _service.Alterar(criado.Id, new VeiculoParcialDTO { Status = StatusManutencao.Manutencao });

            Assert.Equal(StatusManutencao.Manutencao, alterado.Status);
            Assert.Equal("Freio com ruido", alterado.Defeito);
        }

        [Fact]
        public async Task Alterar_com_campos_atualiza_so_os_enviados()
        {
            var criado = await _service.Registrar(Entrada("ABC1234"));

            var alterado = await _service.Alterar(criado.Id, new VeiculoParcialDTO { Defeito = "Pneu careca" });

            Assert.Equal("Pneu careca", alterado.Defeito);
            Assert.Equal("ABC1234", alterado.Placa);
        }

        [Fact]
        public async Task Alterar_com_status_antigo_lanca_regra_de_negocio()
        {
            var criado = await _service.Registrar(Entrada("ABC1234"));

            await Assert.ThrowsAsync<RegraNegocioException>(
                () => _service.Alterar(criado.Id, new VeiculoParcialDTO { Status = "analise" }));
        }
    }
}
