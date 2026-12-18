using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class ChatServiceTests
    {
        private readonly ChatRepositoryFalso _chat = new();
        private readonly UsuarioRepositoryFalso _usuarios = new();
        private readonly JornadaRepositoryFalso _jornadas = new();
        private DateTime _agora = new(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);
        private readonly ChatService _service;

        public ChatServiceTests()
        {
            _usuarios.Itens.Add(new Usuario { Id = 2, Nome = "Josenildo", Matricula = "232.950521", Perfil = Perfis.Motorista });
            _usuarios.Itens.Add(new Usuario { Id = 4, Nome = "Ana", Matricula = "111", Perfil = Perfis.Motorista });
            _usuarios.Itens.Add(new Usuario { Id = 5, Nome = "Inativo", Matricula = "222", Perfil = Perfis.Motorista, Ativo = false });
            _usuarios.Itens.Add(new Usuario { Id = 3, Nome = "Kelvin", Matricula = "258", Perfil = Perfis.AgenteTrafego });
            _service = new ChatService(_chat, _usuarios, _jornadas, () => _agora);
        }

        [Fact]
        public async Task Lista_todos_os_motoristas_ativos_com_a_conversa_mais_recente_no_topo()
        {
            _agora = _agora.AddMinutes(1);
            await _service.EnviarDoMotorista(2, "Bom dia");

            var lista = await _service.ListarConversas();

            Assert.Equal(new[] { "Josenildo", "Ana" }, lista.Select(c => c.Motorista));   // sem o inativo e sem o agente
            Assert.Equal("2", lista[0].Id);
            Assert.Equal("Bom dia", lista[0].UltimaMensagem);
            Assert.Equal(1, lista[0].NaoLidas);
            Assert.Equal(string.Empty, lista[1].AtualizadaEm);
            Assert.All(lista, c => Assert.False(c.Alerta));
        }

        [Fact]
        public async Task Motorista_e_trafego_conversam_e_a_leitura_zera_as_nao_lidas()
        {
            await _service.EnviarDoMotorista(2, "  Pneu furado na rota  ");
            _agora = _agora.AddMinutes(2);
            await _service.MarcarLidaTrafego("2");
            Assert.Equal(0, (await _service.ListarConversas())[0].NaoLidas);

            _agora = _agora.AddMinutes(1);
            var resposta = await _service.EnviarDoTrafego("2", 3, "Já mandamos o socorro");

            Assert.Equal("eu", resposta.Autor);
            var doMotorista = await _service.MinhasMensagens(2);
            Assert.Equal(new[] { "Pneu furado na rota", "Já mandamos o socorro" }, doMotorista.Select(m => m.Texto));
            Assert.Equal(new[] { "motorista", "eu" }, doMotorista.Select(m => m.Autor));
            Assert.Equal(DateTimeKind.Utc, doMotorista[0].EnviadaEm.Kind);
        }

        [Fact]
        public async Task Resposta_do_trafego_marca_como_lidas_as_mensagens_anteriores()
        {
            await _service.EnviarDoMotorista(2, "Atrasei");
            _agora = _agora.AddMinutes(1);
            await _service.EnviarDoTrafego("2", 3, "Ok");

            Assert.Equal(0, (await _service.ListarConversas())[0].NaoLidas);
        }

        [Fact]
        public async Task Mensagem_vazia_e_recusada()
        {
            await Assert.ThrowsAsync<RegraNegocioException>(() => _service.EnviarDoMotorista(2, "   "));
            Assert.Empty(_chat.Itens);
        }

        [Theory]
        [InlineData("3")]     // agente de trafego nao e conversa
        [InlineData("99")]    // nao existe
        [InlineData("abc")]   // id invalido
        public async Task Conversa_que_nao_e_de_motorista_nao_existe(string id)
        {
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.MensagensDaConversa(id));
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.EnviarDoTrafego(id, 3, "oi"));
        }

        [Fact]
        public async Task Abre_conversa_pela_matricula_ou_pelo_nome()
        {
            Assert.Equal("2", (await _service.AbrirConversa(new AbrirConversaDTO { Matricula = "232.950521" })).Id);
            Assert.Equal("4", (await _service.AbrirConversa(new AbrirConversaDTO { Motorista = " ana " })).Id);
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AbrirConversa(new AbrirConversaDTO { Motorista = "Kelvin" }));
        }

        [Fact]
        public async Task Motorista_com_jornada_aberta_aparece_online()
        {
            _jornadas.Operacoes.Add(new Operacao { Id = "o-1", UsuarioId = 4, Status = StatusOperacao.EmRota, IniciadaEm = _agora });

            var lista = await _service.ListarConversas();

            Assert.True(lista.Single(c => c.Id == "4").Online);
            Assert.False(lista.Single(c => c.Id == "2").Online);
        }
    }
}
