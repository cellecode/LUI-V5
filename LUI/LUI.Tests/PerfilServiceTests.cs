using System.Text.Json;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    // PATCH /api/usuarios/me: a tela manda { nome } ou { foto } separados.
    public class PerfilServiceTests
    {
        private readonly UsuarioRepositoryFalso _repositorio = new();
        private readonly ArmazenamentoImagensFalso _imagens = new();
        private readonly UsuarioService _service;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public PerfilServiceTests()
        {
            _repositorio.Itens.Add(new Usuario
            {
                Id = 1,
                Nome = "Administrador",
                Matricula = "admin",
                Perfil = Perfis.Administrador,
                FotoUrl = "data:image/jpeg;base64,FOTO"
            });
            _repositorio.Itens.Add(new Usuario { Id = 2, Nome = "Ana Lima", Matricula = "t1", Perfil = Perfis.AgenteTrafego });
            _repositorio.Itens.Add(new Usuario { Id = 3, Nome = "João Reis", Matricula = "m1", Perfil = Perfis.Motorista });
            // AtualizarPerfil nao usa senha nem token.
            _service = new UsuarioService(_repositorio, null!, null!, _imagens);
        }

        private static AtualizarPerfilDTO Patch(string json) =>
            JsonSerializer.Deserialize<AtualizarPerfilDTO>(json, Json)!;

        [Fact]
        public async Task Salvar_o_nome_nao_apaga_a_foto()
        {
            var u = await _service.AtualizarPerfil(1, Patch("{\"nome\":\"Ana Souza\"}"));

            Assert.Equal("Ana Souza", u.Nome);
            Assert.Equal("data:image/jpeg;base64,FOTO", u.Foto);
        }

        [Fact]
        public async Task Trocar_e_remover_a_foto_sem_mandar_o_nome()
        {
            var trocada = await _service.AtualizarPerfil(1, Patch("{\"foto\":\"data:image/jpeg;base64,NOVA\"}"));
            // O banco guarda so a URL do armazenamento, nunca a imagem.
            Assert.StartsWith(ArmazenamentoImagensFalso.Base + "perfis/1/foto", trocada.Foto);
            Assert.Equal("data:image/jpeg;base64,NOVA", _imagens.Guardadas.Single().DataUrl);
            Assert.Equal("Administrador", trocada.Nome);
            Assert.Equal("data:image/jpeg;base64,FOTO", _imagens.Removidas.Single());   // a antiga e apagada

            var removida = await _service.AtualizarPerfil(1, Patch("{\"foto\":null}"));
            Assert.Null(removida.Foto);
            Assert.Equal(trocada.Foto, _imagens.Removidas.Last());
        }

        [Theory]
        [InlineData("https://exemplo.com/rastreio.png")]
        [InlineData("javascript:alert(1)")]
        public async Task Foto_que_nao_e_imagem_do_app_e_recusada(string foto)
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AtualizarPerfil(1, Patch($"{{\"foto\":\"{foto}\"}}")));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        public async Task Trafego_e_motorista_nao_mudam_o_nome(int id)
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AtualizarPerfil(id, Patch("{\"nome\":\"Outro Nome\"}")));

            // A foto continua liberada.
            var u = await _service.AtualizarPerfil(id, Patch("{\"foto\":\"data:image/jpeg;base64,X\"}"));
            Assert.StartsWith($"{ArmazenamentoImagensFalso.Base}perfis/{id}/foto", u.Foto);
        }

        [Fact]
        public async Task Nome_vazio_e_recusado()
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AtualizarPerfil(1, Patch("{\"nome\":\"  \"}")));
        }
    }
}
