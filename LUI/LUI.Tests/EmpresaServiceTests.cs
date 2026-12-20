using System.Text.Json;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class EmpresaServiceTests
    {
        private const string CnpjValido = "11222333000181";
        private readonly EmpresaRepositoryFalso _repositorio = new();
        private readonly ArmazenamentoImagensFalso _imagens = new();
        private readonly EmpresaService _service;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public EmpresaServiceTests()
        {
            _service = new EmpresaService(_repositorio, _imagens);
        }

        private static EmpresaParcialDTO Patch(string json) =>
            JsonSerializer.Deserialize<EmpresaParcialDTO>(json, Json)!;

        [Fact]
        public async Task Obter_sem_cadastro_devolve_campos_vazios()
        {
            var e = await _service.Obter();
            Assert.Equal("", e.Nome);
            Assert.Null(e.Logo);
        }

        [Fact]
        public async Task Primeiro_salvamento_cria_o_registro()
        {
            var e = await _service.Alterar(Patch($"{{\"nome\":\" Limpa Tudo \",\"cnpj\":\"11.222.333/0001-81\",\"endereco\":\"\",\"telefone\":\"\",\"email\":\"\"}}"));

            Assert.Equal("Limpa Tudo", e.Nome);
            Assert.Equal(CnpjValido, e.Cnpj);
            Assert.NotNull(_repositorio.Registro);
        }

        [Fact]
        public async Task Recusa_cnpj_invalido_e_cadastro_sem_nome()
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Alterar(Patch("{\"nome\":\"X\",\"cnpj\":\"11222333000100\"}")));
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Alterar(Patch("{\"logo\":\"data:image/png;base64,AAAA\"}")));
        }

        [Fact]
        public async Task Logo_muda_sozinha_e_null_remove()
        {
            await _service.Alterar(Patch($"{{\"nome\":\"X\",\"cnpj\":\"{CnpjValido}\"}}"));

            var comLogo = await _service.Alterar(Patch("{\"logo\":\"data:image/png;base64,AAAA\"}"));
            Assert.Equal("X", comLogo.Nome);
            Assert.StartsWith(ArmazenamentoImagensFalso.Base + "empresa/logo", comLogo.Logo);

            var semCampo = await _service.Alterar(Patch("{\"telefone\":\"71 9999-0000\"}"));
            Assert.NotNull(semCampo.Logo);

            var removida = await _service.Alterar(Patch("{\"logo\":null}"));
            Assert.Null(removida.Logo);
            Assert.Equal(comLogo.Logo, _imagens.Removidas.Last());
        }
    }
}
