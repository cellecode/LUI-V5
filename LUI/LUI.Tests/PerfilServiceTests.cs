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
        private readonly UsuarioService _service;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public PerfilServiceTests()
        {
            _repositorio.Itens.Add(new Usuario
            {
                Id = 1, Nome = "Administrador", Matricula = "admin",
                Perfil = Perfis.Administrador, FotoUrl = "data:image/jpeg;base64,FOTO"
            });
            // AtualizarPerfil nao usa senha nem token.
            _service = new UsuarioService(_repositorio, null!, null!);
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
            Assert.Equal("data:image/jpeg;base64,NOVA", trocada.Foto);
            Assert.Equal("Administrador", trocada.Nome);

            var removida = await _service.AtualizarPerfil(1, Patch("{\"foto\":null}"));
            Assert.Null(removida.Foto);
        }

        [Fact]
        public async Task Nome_vazio_e_recusado()
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.AtualizarPerfil(1, Patch("{\"nome\":\"  \"}")));
        }
    }
}
