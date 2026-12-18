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
        private readonly UsuarioRepositoryFalso _usuarios = new();
        private readonly EscalaService _service;

        public EscalaServiceTests()
        {
            // Motoristas cadastrados: o condutor da escala precisa ser um deles.
            var nomes = new[] { "josenildo", "jocelino", "Josimar", "a", "b", "c" };
            for (var i = 0; i < nomes.Length; i++)
                _usuarios.Itens.Add(new Usuario { Id = i + 1, Nome = nomes[i], Perfil = Perfis.Motorista, Ativo = true });
            _usuarios.Itens.Add(new Usuario { Id = 50, Nome = "Kelvin", Perfil = Perfis.AgenteTrafego, Ativo = true });

            _service = new EscalaService(_repositorio, _usuarios);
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

        [Fact]
        public async Task Liga_o_condutor_pela_chave_e_grava_o_nome_do_cadastro()
        {
            var linha = Linha("", "ABC1234");
            linha.CondutorId = 3;

            var e = await _service.Criar(Entrada(StatusEscala.Publicada, linha));

            var gravada = Assert.Single(e.Linhas);
            Assert.Equal(3, gravada.CondutorId);
            Assert.Equal("Josimar", gravada.Condutor);
        }

        [Fact]
        public async Task Nome_sem_id_e_ligado_ao_motorista_unico_com_esse_nome()
        {
            var e = await _service.Criar(Entrada(StatusEscala.Rascunho, Linha("  JOSIMAR ", "ABC1234")));

            Assert.Equal(3, Assert.Single(e.Linhas).CondutorId);
        }

        [Fact]
        public async Task Recusa_condutor_que_nao_e_motorista_cadastrado()
        {
            var naoMotorista = Linha("", "ABC1234");
            naoMotorista.CondutorId = 50;
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Entrada(StatusEscala.Rascunho, naoMotorista)));

            var inexistente = Linha("", "ABC1234");
            inexistente.CondutorId = 999;
            await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Entrada(StatusEscala.Rascunho, inexistente)));

            var nomeDesconhecido = await Assert.ThrowsAsync<RegraNegocioException>(() =>
                _service.Criar(Entrada(StatusEscala.Rascunho, Linha("Fulano", "ABC1234"))));
            Assert.Contains("Linha 1", nomeDesconhecido.Message);
        }

        [Fact]
        public void Escala_mostra_o_nome_atual_do_motorista()
        {
            // A linha foi salva quando o motorista se chamava "Nome Antigo"; depois o cadastro mudou.
            var escala = new Escala
            {
                Linhas =
                {
                    new LinhaEscala
                    {
                        CondutorId = 3,
                        Condutor = "Nome Antigo",
                        CondutorUsuario = new Usuario { Id = 3, Nome = "Nome Novo" }
                    }
                }
            };

            var dto = LUI.API.Mapeamentos.EscalaMapeamento.ParaDto(escala);

            Assert.Equal("Nome Novo", Assert.Single(dto.Linhas).Condutor);
        }
    }
}
