using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Services;
using LUI.Tests.Fakes;
using Xunit;

namespace LUI.Tests
{
    public class JornadaServiceTests
    {
        // 16/12/2026 05:55 em Brasilia
        private static readonly DateTime Agora = new(2026, 12, 16, 8, 55, 0, DateTimeKind.Utc);

        private readonly JornadaRepositoryFalso _repositorio = new();
        private readonly UsuarioRepositoryFalso _usuarios = new();
        private readonly AlertaRepositoryFalso _alertas = new();
        private readonly PontuacaoServiceFalso _pontos = new();
        private readonly RotaService _rotas = new(new RotaRepositoryFalso());
        private readonly EscalaRepositoryFalso _escalas = new();
        private readonly ArmazenamentoImagensFalso _imagens = new();
        private readonly JornadaService _service;
        private DateTime _relogio = Agora;   // avanca para o fim da jornada nos testes

        public JornadaServiceTests()
        {
            _usuarios.Itens.Add(new Usuario { Id = 3, Nome = "Josenildo", Matricula = "232.950521", Perfil = Perfis.Motorista });
            // Escala publicada do dia com o Josenildo (id 3): de onde o check-in tira veiculo, rota e horarios.
            _escalas.Itens.Add(new Escala
            {
                Id = 1,
                Data = new DateOnly(2026, 12, 16),
                Status = StatusEscala.Publicada,
                Linhas = { new LinhaEscala { CondutorId = 3, Condutor = "Josenildo", Placa = "ABC-3134", TipoVeiculo = "Toco 8t", Setor = "boca da mata", Saida = "06:00", Chegada = "12:00" } }
            });
            _service = new JornadaService(_repositorio, _usuarios, _alertas, _pontos, _rotas, _escalas, _imagens, () => _relogio);
        }

        private static NovaJornadaDTO Checkin(string? id = "o-1") => new()
        {
            Id = id,
            Placa = "ABC-3134",
            TipoVeiculo = "Toco",
            Rota = "boca da mata",
            Horario = "06:00",
            HorarioRetorno = "12:00",
            IniciadaEm = Agora
        };

        private FimJornadaDTO Fim(DateTime fim, string? defeitoRetorno = null)
        {
            _relogio = fim;
            return FimDto(fim, defeitoRetorno);
        }

        private static FimJornadaDTO FimDto(DateTime fim, string? defeitoRetorno) => new()
        {
            ChecklistEntrada = new() { ["freios"] = "ok", ["farois"] = "ok" },
            ChecklistRetorno = defeitoRetorno == null
                ? new() { ["freios"] = "ok", ["limpeza"] = "ok" }
                : new() { [defeitoRetorno] = "defeito", ["limpeza"] = "ok" },
            Pontos = new() { new() { Nome = "P1", Rua = "Rua A", Foto = "data:image/jpeg;base64,AAA" } },
            Agentes = new() { "José Gomez", "Alejandro Sanz" },
            ComprovanteBafometro = "bafometro.jpg",
            PesoColetadoKg = 8540.5m,
            FinalizadaEm = fim
        };

        [Fact]
        public async Task Checkin_usa_veiculo_rota_e_horarios_da_escala_e_nao_os_do_app()
        {
            var dto = Checkin();
            dto.Placa = "ZZZ-9999";
            dto.TipoVeiculo = "Truck";
            dto.Rota = "outra rota";
            dto.Horario = "23:59";          // horarios inventados dariam pontos de "no horario"
            dto.HorarioRetorno = "23:59";

            var op = await _service.Checkin(3, dto);

            Assert.Equal("ABC-3134", op.Placa);
            Assert.Equal("Toco", op.TipoVeiculo);
            Assert.Equal("boca da mata", op.Rota);
            Assert.Equal("06:00", op.Horario);
            Assert.Equal("12:00", op.HorarioRetorno);
        }

        [Fact]
        public async Task Checkin_sem_escala_publicada_e_recusado()
        {
            _escalas.Itens.Clear();

            await Assert.ThrowsAsync<RegraNegocioException>(() => _service.Checkin(3, Checkin()));
        }

        [Fact]
        public async Task Checkin_ignora_escala_passada_rascunho_e_de_outro_motorista_e_usa_a_proxima()
        {
            _escalas.Itens.Clear();
            Escala Nova(int dia, string status, int condutor, string placa) => new()
            {
                Data = new DateOnly(2026, 12, dia),
                Status = status,
                Linhas = { new LinhaEscala { CondutorId = condutor, Placa = placa, TipoVeiculo = "Agilix 4t", Setor = "S", Saida = "07:00", Chegada = "13:00" } }
            };
            _escalas.Itens.Add(Nova(15, StatusEscala.Publicada, 3, "AAA-1111"));   // ontem
            _escalas.Itens.Add(Nova(16, StatusEscala.Rascunho, 3, "BBB-2222"));    // hoje, mas rascunho
            _escalas.Itens.Add(Nova(16, StatusEscala.Publicada, 9, "CCC-3333"));   // hoje, outro motorista
            _escalas.Itens.Add(Nova(18, StatusEscala.Publicada, 3, "EEE-5555"));
            _escalas.Itens.Add(Nova(17, StatusEscala.Publicada, 3, "DDD-4444"));   // a proxima

            var op = await _service.Checkin(3, Checkin());

            Assert.Equal("DDD-4444", op.Placa);
            Assert.Equal("Agilix", op.TipoVeiculo);
        }

        [Fact]
        public async Task Checkin_abre_a_jornada_com_os_dados_da_escala()
        {
            var op = await _service.Checkin(3, Checkin());

            Assert.Equal("o-1", op.Id);
            Assert.Equal(StatusOperacao.Checkin, op.Status);
            Assert.Equal("Josenildo", op.Motorista);
            Assert.Equal("ABC-3134", op.Placa);
            Assert.Equal("o-1", (await _service.MinhaJornada(3))!.Id);
        }

        [Fact]
        public async Task Rota_cadastrada_depois_do_checkin_chega_na_jornada_ate_o_primeiro_ponto_coletado()
        {
            var op = await _service.Checkin(3, Checkin());
            Assert.Empty(op.PontosColeta);

            await _rotas.Criar(new RotaEntradaDTO
            {
                Nome = "Rota Boca da Mata",
                Setor = "boca da mata",
                Pontos = new()
            {
                new() { Nome = "Praça", Endereco = "Rua A" }
            }
            });
            var agora = await _service.MinhaJornada(3);
            Assert.Equal("Praça", Assert.Single(agora!.PontosColeta).Nome);

            // Depois do primeiro ponto coletado, a lista nao muda mais.
            await _service.AtualizarProgresso(op.Id, 3, 50);
            var rota = (await _rotas.Listar()).Single();
            await _rotas.Atualizar(rota.Id, new RotaEntradaDTO
            {
                Nome = rota.Nome,
                Setor = rota.Setor,
                Pontos = new()
            {
                new() { Nome = "Feira", Endereco = "Rua B" },
                new() { Nome = "Mercado", Endereco = "Rua C" }
            }
            });
            Assert.Equal("Praça", Assert.Single((await _service.MinhaJornada(3))!.PontosColeta).Nome);
        }

        [Fact]
        public async Task Checkin_traz_os_pontos_da_rota_do_setor()
        {
            await _rotas.Criar(new RotaEntradaDTO
            {
                Nome = "Rota Boca da Mata",
                Setor = "boca da mata",
                Pontos = new()
            {
                new() { Nome = "Praça", Endereco = "Rua A" },
                new() { Nome = "Feira", Endereco = "Rua B" }
            }
            });

            var op = await _service.Checkin(3, Checkin());

            Assert.Equal(new[] { "Praça", "Feira" }, op.PontosColeta.Select(p => p.Nome));
            Assert.Equal("Rua B", op.PontosColeta[1].Rua);
        }

        [Fact]
        public async Task Checkin_repetido_devolve_o_mesmo_e_segundo_checkin_e_recusado()
        {
            await _service.Checkin(3, Checkin());
            Assert.Equal("o-1", (await _service.Checkin(3, Checkin())).Id);   // reenvio offline
            await Assert.ThrowsAsync<ConflitoException>(() => _service.Checkin(3, Checkin("o-2")));
        }

        [Fact]
        public async Task Progresso_coloca_em_rota()
        {
            await _service.Checkin(3, Checkin());
            var op = await _service.AtualizarProgresso("o-1", 3, 50);
            Assert.Equal(StatusOperacao.EmRota, op.Status);
            Assert.Equal(50, op.Progresso);
        }

        [Fact]
        public async Task Finalizar_no_horario_da_todos_os_pontos_e_gera_a_viagem()
        {
            await _service.Checkin(3, Checkin());
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));   // 11:55 em Brasilia

            Assert.Equal(StatusOperacao.Concluido, r.Operacao.Status);
            Assert.Equal(370, r.Pontos.Sum(p => p.Pontos));
            Assert.Equal(4, _pontos.Concedidos.Count);
            Assert.Null(await _service.MinhaJornada(3));

            var v = Assert.Single(await _service.MinhasViagens(3));
            Assert.Equal(370, v.PontosRanking);
            Assert.Equal(8540.5m, v.PesoColetadoKg);   // peso do checklist de retorno vai para a viagem (e o PDF)
            Assert.Equal(new[] { "José Gomez", "Alejandro Sanz" }, v.Agentes);
            // A foto foi para o armazenamento; a viagem guarda so a URL.
            var foto = Assert.Single(v.Fotos);
            Assert.Equal($"{ArmazenamentoImagensFalso.Base}viagens/{v.Id}/f-1-1.jpg", foto.Url);
            Assert.Equal("data:image/jpeg;base64,AAA", _imagens.Guardadas.Single().DataUrl);
            Assert.Contains(v.Checklist, s => s.Etapa == "ida" && s.Itens.Any(i => i.Pergunta == "Freios" && i.Resposta == "conforme"));
            Assert.Empty(await _service.ListarRequerimentos());
        }

        [Theory]
        [InlineData("data:image/jpeg;base64,BAFO", "jpg")]
        [InlineData("data:application/pdf;base64,JVBERi0=", "pdf")]
        public async Task Comprovante_do_bafometro_e_o_primeiro_anexo_da_viagem(string arquivo, string extensao)
        {
            await _service.Checkin(3, Checkin());
            var fim = Fim(Agora.AddHours(6));
            fim.ComprovanteBafometro = "bafometro." + extensao;
            fim.ComprovanteBafometroArquivo = arquivo;

            await _service.Finalizar("o-1", 3, fim);

            var v = Assert.Single(await _service.MinhasViagens(3));
            var viagem = await _service.MinhaViagem(v.Id, 3);
            Assert.Equal(2, viagem.Fotos.Count);
            Assert.Equal("bafometro", viagem.Fotos[0].Id);                  // antes dos pontos de coleta
            Assert.Equal("Comprovante do bafômetro", viagem.Fotos[0].Legenda);
            Assert.EndsWith("." + extensao, viagem.Fotos[0].Url);
            Assert.StartsWith(ArmazenamentoImagensFalso.Base, viagem.Fotos[0].Url);   // so a URL fica no banco
            Assert.Equal("f-1", viagem.Fotos[1].Id);
            Assert.Equal(("viagens/" + v.Id, "bafometro", arquivo), _imagens.Guardadas[0]);
        }

        [Fact]
        public async Task Sem_comprovante_a_viagem_fica_so_com_as_fotos_dos_pontos()
        {
            await _service.Checkin(3, Checkin());
            await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));

            var v = Assert.Single(await _service.MinhasViagens(3));
            Assert.Equal(new[] { "f-1" }, (await _service.MinhaViagem(v.Id, 3)).Fotos.Select(f => f.Id));
        }

        [Fact]
        public async Task Finalizar_atrasado_com_defeito_novo_perde_pontos_e_vira_requerimento_de_manutencao()
        {
            await _service.Checkin(3, Checkin());
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(8), defeitoRetorno: "freios"));   // 13:55

            Assert.Equal(new[] { "jornada-concluida", "saida-no-horario" }, r.Pontos.Select(p => p.Regra));
            var req = Assert.Single(await _service.ListarRequerimentos());
            Assert.Equal("ABC-3134", req.Placa);
            Assert.Contains(req.Checklist, s => s.Itens.Any(i => i.Pergunta == "Freios" && i.Resposta == "nao-conforme"));
        }

        [Fact]
        public async Task Alertas_vao_para_as_notificacoes_e_so_acidente_vai_para_a_administracao()
        {
            await _service.Checkin(3, Checkin());
            await _service.EnviarAlerta(3, AlertaOperacao.Atraso);
            await _service.EnviarAlerta(3, AlertaOperacao.Atraso);   // reenvio: nao duplica
            _relogio = Agora.AddMinutes(10);
            await _service.EnviarAlerta(3, AlertaOperacao.Acidente);

            var alertas = new AlertaService(_alertas);
            var notificacoes = await alertas.Notificacoes();
            Assert.Equal(2, notificacoes.Count);
            Assert.All(notificacoes, n => Assert.False(n.Lida));
            Assert.StartsWith("Acidente", notificacoes[0].Titulo);

            var acidente = Assert.Single(await alertas.Acidentes());
            Assert.Null(acidente.Gravidade);
            Assert.True((await alertas.DefinirCiencia(int.Parse(acidente.Id), true)).Ciente);

            await alertas.MarcarTodasLidas();
            Assert.All(await alertas.Notificacoes(), n => Assert.True(n.Lida));
        }

        [Fact]
        public async Task Jornada_concluida_na_noite_anterior_continua_no_quadro_de_manha()
        {
            _relogio = new DateTime(2026, 12, 17, 2, 0, 0, DateTimeKind.Utc);   // 16/12 23:00 em Brasilia
            await _service.Checkin(3, Checkin());
            _repositorio.Operacoes[0].IniciadaEm = _relogio;
            await _service.Finalizar("o-1", 3, Fim(_relogio.AddMinutes(30)));

            _relogio = new DateTime(2026, 12, 17, 4, 0, 0, DateTimeKind.Utc);   // 17/12 01:00 em Brasilia
            Assert.Single(await _service.ListarOperacoes());

            _relogio = new DateTime(2026, 12, 17, 16, 0, 0, DateTimeKind.Utc);  // 17/12 13:00: ja saiu
            Assert.Empty(await _service.ListarOperacoes());
        }

        [Fact]
        public async Task Finalizar_duas_vezes_nao_pontua_de_novo()
        {
            await _service.Checkin(3, Checkin());
            await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));
            var r = await _service.Finalizar("o-1", 3, Fim(Agora.AddHours(6)));

            Assert.Equal(370, r.Pontos.Sum(p => p.Pontos));
            Assert.Equal(4, _pontos.Concedidos.Count);
            Assert.Single(_repositorio.Viagens);
        }

        [Fact]
        public async Task Alerta_de_acidente_atendido_rende_pontos_ao_trafego()
        {
            await _service.Checkin(3, Checkin());
            var a = await _service.EnviarAlerta(3, AlertaOperacao.Acidente);
            Assert.Equal("acidente", a.Operacao!.Alerta);

            var op = await _service.AtenderChamado("o-1", 2, new OperacaoParcialDTO());
            Assert.Null(op.Alerta);
            Assert.Equal((2, RegrasPontos.ChamadoAcidente), (_pontos.Concedidos[0].UsuarioId, _pontos.Concedidos[0].Regra));
        }

        [Fact]
        public async Task Outro_motorista_nao_mexe_na_jornada()
        {
            await _service.Checkin(3, Checkin());
            await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarProgresso("o-1", 99, 10));
        }
    }
}
