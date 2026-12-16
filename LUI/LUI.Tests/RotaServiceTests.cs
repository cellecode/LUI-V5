using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class RotaServiceTests
    {
        private readonly RotaService _service = new(new RotaRepositoryFalso());

        private static RotaEntradaDTO Rota(string nome, string setor, params PontoRotaDTO[] pontos) =>
            new() { Nome = nome, Setor = setor, Pontos = pontos.ToList() };

        private static PontoRotaDTO Ponto(string bairro, string rua) => new() { Nome = bairro, Endereco = rua };

        [Fact]
        public async Task Cria_ignorando_linhas_vazias()
        {
            var r = await _service.Criar(Rota("Rota Pituba", "pituba",
                Ponto("Pituba", "Rua Ceará"), new PontoRotaDTO(), Ponto(" Itaigara ", " Rua Rubem Berta ")));

            Assert.Equal(2, r.Pontos.Count);
            Assert.Equal(("Itaigara", "Rua Rubem Berta"), (r.Pontos[1].Nome, r.Pontos[1].Endereco));
        }

        [Fact]
        public async Task Ponto_sem_rua_ou_sem_bairro_e_recusado()
        {
            var semRua = await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Rota("Outra", "x", Ponto("Pituba", "Rua A"), Ponto("Barra", ""))));
            Assert.Contains("Ponto 2", semRua.Message);
            Assert.Contains("rua", semRua.Message);

            var semBairro = await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Rota("Outra", "x", Ponto("", "Rua A"))));
            Assert.Contains("bairro", semBairro.Message);
        }

        [Fact]
        public async Task Nome_de_rota_repetido_e_recusado()
        {
            await _service.Criar(Rota("Rota Pituba", "pituba"));
            await Assert.ThrowsAsync<ConflitoException>(() => _service.Criar(Rota("Rota Pituba", "outro")));
        }

        [Fact]
        public async Task Pontos_da_rota_sao_achados_pelo_setor_da_escala_sem_acento_e_maiusculas()
        {
            await _service.Criar(Rota("Rota 1", "Boca da Mata", Ponto("Praça", "Rua A, 10")));

            var pontos = await _service.PontosDaRota("  boca da  mata ");

            var p = Assert.Single(pontos);
            Assert.Equal((1, "Praça", "Rua A, 10"), (p.Id, p.Nome, p.Rua));
            Assert.Empty(await _service.PontosDaRota("pituba"));
        }
    }
}
