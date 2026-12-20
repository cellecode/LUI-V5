using System.Globalization;
using System.Text.RegularExpressions;
using LUI.API.Armazenamento;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    // Jornada do motorista: check-in, progresso da coleta, fim (viagem no historico, pontos e requerimento)
    // e alertas ao trafego.
    public class JornadaService : IJornadaService
    {
        private static readonly Regex Hora = new(@"^([01]?\d|2[0-3]):[0-5]\d$", RegexOptions.Compiled);
        private const int ToleranciaMinutos = 10;   // igual a TOLERANCIA_MINUTOS do front
        public const string IdComprovanteBafometro = "bafometro";   // id do anexo na lista de fotos da viagem

        private readonly IJornadaRepository _repository;
        private readonly IUsuarioRepository _usuarios;
        private readonly IAlertaRepository _alertas;
        private readonly IPontuacaoService _pontuacao;
        private readonly IRotaService _rotas;
        private readonly IEscalaRepository _escalas;
        private readonly IArmazenamentoImagens _imagens;
        private readonly Func<DateTime> _agoraUtc;

        public JornadaService(IJornadaRepository repository, IUsuarioRepository usuarios, IAlertaRepository alertas,
            IPontuacaoService pontuacao, IRotaService rotas, IEscalaRepository escalas, IArmazenamentoImagens imagens,
            Func<DateTime>? agoraUtc = null)
        {
            _repository = repository;
            _usuarios = usuarios;
            _alertas = alertas;
            _pontuacao = pontuacao;
            _rotas = rotas;
            _escalas = escalas;
            _imagens = imagens;
            _agoraUtc = agoraUtc ?? (() => DateTime.UtcNow);
        }

        // ─── Motorista ───

        public async Task<OperacaoDTO?> MinhaJornada(int usuarioId)
        {
            var operacao = await _repository.OperacaoAberta(usuarioId);
            if (operacao == null) return null;

            // Rota cadastrada ou alterada pelo trafego depois do check-in: enquanto nenhum ponto foi
            // coletado, a jornada acompanha os pontos atuais da rota. Depois disso a lista fica congelada,
            // para nao embaralhar os pontos ja marcados pelo motorista.
            if (operacao.Progresso == 0)
            {
                var atuais = JornadaMapeamento.Escrever(await _rotas.PontosDaRota(operacao.Rota));
                if (atuais != operacao.PontosColetaJson)
                {
                    operacao.PontosColetaJson = atuais;
                    await _repository.Salvar();
                }
            }
            return operacao.ParaDto();
        }

        public async Task<OperacaoDTO> Checkin(int usuarioId, NovaJornadaDTO dto)
        {
            // Reenvio do mesmo check-in (ex.: feito sem internet): devolve o que ja foi gravado.
            if (!string.IsNullOrWhiteSpace(dto.Id))
            {
                var existente = await _repository.BuscarOperacao(dto.Id.Trim());
                if (existente != null)
                {
                    if (existente.UsuarioId != usuarioId)
                        throw new ConflitoException("Identificador de jornada já usado.");
                    return existente.ParaDto();
                }
            }

            if (await _repository.OperacaoAberta(usuarioId) != null)
                throw new ConflitoException("Você já tem uma jornada em andamento. Finalize-a antes de fazer um novo check-in.");

            var usuario = await _usuarios.BuscarPorId(usuarioId) ?? throw new NaoEncontradoException("Usuário não encontrado.");
            var iniciadaEm = MomentoInformado(dto.IniciadaEm, minimo: null);

            // Veiculo, rota e horarios vem da escala publicada, nunca do app: os horarios
            // decidem os pontos de saida e retorno no horario.
            var linha = await MinhaLinhaNaEscala(usuarioId, DateOnly.FromDateTime(HorarioBrasilia.Local(iniciadaEm)))
                ?? throw new RegraNegocioException("Você ainda não está em uma escala publicada. Fale com o tráfego.");

            var placa = linha.Placa.Trim().ToUpperInvariant();
            var horario = Hora.IsMatch(linha.Saida) ? linha.Saida : string.Empty;
            var retorno = Hora.IsMatch(linha.Chegada) ? linha.Chegada : string.Empty;

            var operacao = new Operacao
            {
                Id = string.IsNullOrWhiteSpace(dto.Id) ? $"o-{Guid.NewGuid()}" : dto.Id.Trim(),
                UsuarioId = usuarioId,
                Motorista = usuario.Nome,
                MatriculaMotorista = usuario.Matricula,
                Placa = placa,
                TipoVeiculo = TipoDoVeiculo(linha.TipoVeiculo),
                Rota = linha.Setor.Trim(),
                Horario = horario,
                HorarioRetorno = retorno,
                Status = StatusOperacao.Checkin,
                IniciadaEm = iniciadaEm
            };
            // Pontos de coleta da rota cadastrada para o setor da escala.
            operacao.PontosColetaJson = JornadaMapeamento.Escrever(await _rotas.PontosDaRota(operacao.Rota));

            await _repository.AdicionarOperacao(operacao);
            return operacao.ParaDto();
        }

        public async Task<OperacaoDTO> AtualizarProgresso(string id, int usuarioId, int progresso)
        {
            var operacao = await MinhaOperacaoOuFalhar(id, usuarioId);
            if (operacao.Status == StatusOperacao.Concluido) return operacao.ParaDto();   // envio atrasado: ignora

            operacao.Progresso = Math.Clamp(progresso, 0, 100);
            if (operacao.Progresso > 0) operacao.Status = StatusOperacao.EmRota;

            await _repository.Salvar();
            return operacao.ParaDto();
        }

        public async Task<RespostaFinalizarDTO> Finalizar(string id, int usuarioId, FimJornadaDTO dto)
        {
            var operacao = await MinhaOperacaoOuFalhar(id, usuarioId);

            // Reenvio (ex.: finalizada sem internet): devolve o resultado ja gravado, sem pontuar de novo.
            if (operacao.Status == StatusOperacao.Concluido)
            {
                var anterior = await _repository.ViagemDaOperacao(operacao.Id);
                return await Resposta(operacao, usuarioId,
                    anterior == null ? new() : JornadaMapeamento.Ler<List<PontosGanhosDTO>>(anterior.GanhosJson) ?? new());
            }

            ValidarChecklist(dto.ChecklistEntrada, "saída");
            ValidarChecklist(dto.ChecklistRetorno, "retorno");
            var tiposInvalidos = dto.TiposDefeito.Where(t => !ChecklistViagem.TiposDefeito.ContainsKey(t)).ToList();
            if (tiposInvalidos.Count > 0)
                throw new RegraNegocioException("Tipo de defeito inválido.");

            var fim = MomentoInformado(dto.FinalizadaEm, minimo: operacao.IniciadaEm);
            var ganhos = PontosDaJornada(operacao, fim, dto.ChecklistEntrada, dto.ChecklistRetorno);

            operacao.Status = StatusOperacao.Concluido;
            operacao.Progresso = 100;
            operacao.Alerta = null;
            operacao.FinalizadaEm = fim;

            var viagem = await MontarViagem(operacao, dto, fim, ganhos);
            await _repository.AdicionarViagem(viagem);   // grava a viagem e o fim da operacao juntos

            foreach (var g in ganhos)
                await _pontuacao.Conceder(usuarioId, g.Regra, $"jornada:{operacao.Id}:{g.Regra}");

            // Defeitos e requerimento ficam na viagem e aparecem em "Requerimentos de manutencao".
            // A frota e so para veiculos com grandes estragos, registrados pelo trafego.

            return await Resposta(operacao, usuarioId, ganhos);
        }

        public async Task<RespostaAlertaDTO> EnviarAlerta(int usuarioId, string tipo)
        {
            if (!AlertaOperacao.Todos.Contains(tipo))
                throw new RegraNegocioException("Tipo de alerta inválido. Use atraso ou acidente.");

            var operacao = await _repository.OperacaoAberta(usuarioId)
                ?? throw new RegraNegocioException("Faça o check-in antes de enviar um alerta.");

            var agora = _agoraUtc();
            operacao.Alerta = tipo;
            operacao.AlertaEm = agora;
            await _repository.Salvar();

            // Vai para as notificacoes do trafego (e, se for acidente, da administracao).
            // Reenvio do mesmo alerta em poucos minutos (ex.: fila sem internet) nao duplica.
            var anterior = await _alertas.UltimoDaOperacao(operacao.Id, tipo);
            if (anterior == null || agora - anterior.CriadoEm > TimeSpan.FromMinutes(2))
            {
                await _alertas.Adicionar(new AlertaMotorista
                {
                    Tipo = tipo,
                    OperacaoId = operacao.Id,
                    UsuarioId = operacao.UsuarioId,
                    Motorista = operacao.Motorista,
                    MatriculaMotorista = operacao.MatriculaMotorista,
                    Placa = operacao.Placa,
                    Rota = operacao.Rota,
                    CriadoEm = agora
                });
            }

            return new RespostaAlertaDTO { Ok = true, Operacao = operacao.ParaDto() };
        }

        public async Task<List<ViagemDTO>> MinhasViagens(int usuarioId) =>
            (await _repository.ListarViagens(usuarioId)).Select(v => v.ParaDto()).ToList();

        public async Task<ViagemDTO> MinhaViagem(string id, int usuarioId)
        {
            var viagem = await _repository.BuscarViagem(id);
            if (viagem == null || viagem.UsuarioId != usuarioId)
                throw new NaoEncontradoException("Viagem não encontrada.");
            return viagem.ParaDto();
        }

        // ─── Trafego ───

        // Quadro de operacoes: jornadas abertas e as concluidas hoje ou nas ultimas 12 horas
        // (sem a janela, uma jornada da noite sumia do quadro a meia-noite).
        public async Task<List<OperacaoDTO>> ListarOperacoes()
        {
            var agora = _agoraUtc();
            var inicioDoDia = HorarioBrasilia.ParaUtc(HorarioBrasilia.Local(agora).Date);
            var desde = new[] { inicioDoDia, agora.AddHours(-12) }.Min();
            return (await _repository.ListarOperacoes(desde)).Select(o => o.ParaDto()).ToList();
        }

        // O trafego so pode marcar o chamado como atendido ({ alerta: null }).
        public async Task<OperacaoDTO> AtenderChamado(string id, int usuarioId, OperacaoParcialDTO dto)
        {
            if (dto.Alerta != null)
                throw new RegraNegocioException("O tráfego só pode marcar o chamado como atendido.");

            var operacao = await _repository.BuscarOperacao(id) ?? throw new NaoEncontradoException("Operação não encontrada.");
            if (operacao.Alerta == null) return operacao.ParaDto();

            var eraAcidente = operacao.Alerta == AlertaOperacao.Acidente;
            var chave = $"acidente:{operacao.Id}:{operacao.AlertaEm?.Ticks}";
            operacao.Alerta = null;
            await _repository.Salvar();

            // Atender um chamado de acidente rende pontos a quem atendeu.
            if (eraAcidente)
                await _pontuacao.Conceder(usuarioId, RegrasPontos.ChamadoAcidente, chave);

            return operacao.ParaDto();
        }

        public async Task<List<ViagemDTO>> ListarViagens() =>
            (await _repository.ListarViagens(null)).Select(v => v.ParaDto()).ToList();

        // Requerimentos de manutencao: viagens em que o motorista apontou defeito no checklist
        // ou preencheu o requerimento. Sem fotos (a lista fica leve) e sem classificar gravidade.
        public async Task<List<ViagemDTO>> ListarRequerimentos() =>
            (await _repository.ListarRequerimentos()).Select(v => v.ParaDto()).ToList();

        public async Task<ViagemDTO> ObterViagem(string id) =>
            (await _repository.BuscarViagem(id) ?? throw new NaoEncontradoException("Viagem não encontrada.")).ParaDto();

        // ─── Regras ───

        // Mesmas regras de pontosDaJornada (front/src/app/core/data/pontuacao.ts).
        public static List<PontosGanhosDTO> PontosDaJornada(Operacao op, DateTime fimUtc,
            Dictionary<string, string> entrada, Dictionary<string, string> retorno)
        {
            var lista = new List<PontosGanhosDTO> { Ganho(RegrasPontos.JornadaConcluida) };
            var tolerancia = TimeSpan.FromMinutes(ToleranciaMinutos);
            var inicio = HorarioBrasilia.Local(op.IniciadaEm);
            var fim = HorarioBrasilia.Local(fimUtc);

            var saidaPrevista = NoDia(inicio, op.Horario);
            if (saidaPrevista != null && inicio <= saidaPrevista.Value + tolerancia)
                lista.Add(Ganho(RegrasPontos.SaidaNoHorario));

            var voltaPrevista = NoDia(inicio, op.HorarioRetorno);
            // Turno que vira a noite (ex.: 22:00 as 06:00): a volta e no dia seguinte.
            if (voltaPrevista != null && saidaPrevista != null && voltaPrevista <= saidaPrevista)
                voltaPrevista = voltaPrevista.Value.AddDays(1);
            if (voltaPrevista != null && fim <= voltaPrevista.Value + tolerancia)
                lista.Add(Ganho(RegrasPontos.RetornoNoHorario));

            var defeitoNovo = retorno.Any(r => r.Value == "defeito" && entrada.GetValueOrDefault(r.Key) != "defeito");
            if (!defeitoNovo) lista.Add(Ganho(RegrasPontos.RetornoSemNovoDefeito));

            return lista;
        }

        private static PontosGanhosDTO Ganho(string codigo)
        {
            var r = RegrasPontos.Buscar(codigo);
            return new PontosGanhosDTO { Regra = r.Codigo, Pontos = r.Pontos, Descricao = r.Titulo };
        }

        private static DateTime? NoDia(DateTime baseLocal, string hhmm)
        {
            if (!Hora.IsMatch(hhmm ?? string.Empty)) return null;
            var partes = hhmm!.Split(':');
            return baseLocal.Date.AddHours(int.Parse(partes[0], CultureInfo.InvariantCulture)).AddMinutes(int.Parse(partes[1], CultureInfo.InvariantCulture));
        }

        private static readonly Dictionary<string, string> Respostas = new()
        {
            ["ok"] = "conforme",
            ["defeito"] = "nao-conforme",
            ["na"] = "nao-se-aplica"
        };

        private static void ValidarChecklist(Dictionary<string, string> respostas, string nome)
        {
            foreach (var (id, valor) in respostas)
            {
                if (ChecklistViagem.Pergunta(id) == null || !Respostas.ContainsKey(valor))
                    throw new RegraNegocioException($"Checklist de {nome} com item ou resposta inválida.");
            }
        }

        private async Task<Viagem> MontarViagem(Operacao op, FimJornadaDTO dto, DateTime fim, List<PontosGanhosDTO> ganhos)
        {
            var viagemId = $"v-{Guid.NewGuid()}";

            var checklist = Secoes(ChecklistViagem.Entrada, "ida", dto.ChecklistEntrada)
                .Concat(Secoes(ChecklistViagem.Retorno, "volta", dto.ChecklistRetorno))
                .ToList();

            var observacoesChecklist = new List<ObservacaoChecklistDTO>();
            var obsEntrada = (dto.ObservacaoEntrada ?? string.Empty).Trim();
            if (obsEntrada.Length > 0)
                observacoesChecklist.Add(new ObservacaoChecklistDTO { Titulo = "Checklist de saída", Texto = obsEntrada });

            var descricaoDefeito = (dto.DescricaoDefeito ?? string.Empty).Trim();
            RequerimentoManutencaoDTO? requerimento = dto.TiposDefeito.Count > 0 || descricaoDefeito.Length > 0
                ? new RequerimentoManutencaoDTO
                {
                    Tipos = dto.TiposDefeito.Select(t => ChecklistViagem.TiposDefeito[t]).ToList(),
                    Descricao = descricaoDefeito
                }
                : null;

            // Cada foto vai para o armazenamento de imagens; a viagem guarda so a URL.
            var fotos = new List<FotoViagemDTO>();

            // Primeiro anexo: o comprovante do bafometro (foto ou PDF).
            if (ImagemDataUrl.EhDataUrlDeImagemOuPdf(dto.ComprovanteBafometroArquivo))
            {
                fotos.Add(new FotoViagemDTO
                {
                    Id = IdComprovanteBafometro,
                    Url = await _imagens.Guardar(dto.ComprovanteBafometroArquivo!, $"viagens/{viagemId}", "bafometro", aceitaPdf: true),
                    Legenda = "Comprovante do bafômetro",
                    EnviadaEm = fim
                });
            }

            foreach (var (p, i) in dto.Pontos.Select((p, i) => (p, i)))
            {
                if (!ImagemDataUrl.EhDataUrl(p.Foto)) continue;
                var id = $"f-{i + 1}";
                fotos.Add(new FotoViagemDTO
                {
                    Id = id,
                    Url = await _imagens.Guardar(p.Foto, $"viagens/{viagemId}", id),
                    Legenda = string.Join(" — ", new[] { p.Nome, p.Rua }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    EnviadaEm = fim
                });
            }

            var observacoesPontos = dto.Pontos
                .Where(p => !string.IsNullOrWhiteSpace(p.Observacao))
                .Select(p => $"{p.Nome}: {p.Observacao.Trim()}");

            var agentes = dto.Agentes.Select(a => a.Trim()).Where(a => a.Length > 0).Distinct().Take(10).ToList();

            return new Viagem
            {
                Id = viagemId,
                OperacaoId = op.Id,
                UsuarioId = op.UsuarioId,
                Motorista = op.Motorista,
                MatriculaMotorista = op.MatriculaMotorista,
                Placa = op.Placa,
                TipoVeiculo = op.TipoVeiculo,
                Local = op.Rota,
                Rota = op.Rota,
                Inicio = op.IniciadaEm,
                Fim = fim,
                PesoColetadoKg = Math.Round(dto.PesoColetadoKg ?? 0m, 2),
                Observacoes = Limitar(string.Join("\n", observacoesPontos), 4000),
                ChecklistEnviadoEm = fim,
                PontosRanking = ganhos.Sum(g => g.Pontos),
                ComprovanteBafometro = Limitar((dto.ComprovanteBafometro ?? string.Empty).Trim(), 200),
                ChecklistJson = JornadaMapeamento.Escrever(checklist),
                ObservacoesChecklistJson = JornadaMapeamento.Escrever(observacoesChecklist),
                RequerimentoJson = requerimento == null ? null : JornadaMapeamento.Escrever(requerimento),
                AgentesJson = JornadaMapeamento.Escrever(agentes),
                FotosJson = JornadaMapeamento.Escrever(fotos),
                GanhosJson = JornadaMapeamento.Escrever(ganhos)
            };
        }

        private static IEnumerable<SecaoChecklistDTO> Secoes(string etapa, string rotulo, Dictionary<string, string> respostas) =>
            ChecklistViagem.DaEtapa(etapa)
                .Select(s => new SecaoChecklistDTO
                {
                    Titulo = s.Titulo,
                    Etapa = rotulo,
                    Itens = s.Itens.Where(i => respostas.ContainsKey(i.Id))
                        .Select(i => new ItemChecklistDTO { Pergunta = i.Pergunta, Resposta = Respostas[respostas[i.Id]] })
                        .ToList()
                })
                .Where(s => s.Itens.Count > 0);

        private async Task<RespostaFinalizarDTO> Resposta(Operacao op, int usuarioId, List<PontosGanhosDTO> ganhos)
        {
            var usuario = await _usuarios.BuscarPorId(usuarioId) ?? throw new NaoEncontradoException("Usuário não encontrado.");
            return new RespostaFinalizarDTO { Operacao = op.ParaDto(), Usuario = usuario.ParaSessaoDto(), Pontos = ganhos };
        }

        private async Task<Operacao> MinhaOperacaoOuFalhar(string id, int usuarioId)
        {
            var operacao = await _repository.BuscarOperacao(id);
            if (operacao == null || operacao.UsuarioId != usuarioId)
                throw new NaoEncontradoException("Jornada não encontrada.");
            return operacao;
        }

        // Horario enviado pelo aparelho (vale tambem quando a acao foi feita sem internet).
        // Aceito ate 5 min no futuro e 2 dias no passado; fora disso vale o horario do servidor.
        // Linha do motorista na escala publicada: a do dia; se nao houver, a proxima
        // (mesma regra de encontrarMinhaLinha no front).
        private async Task<LinhaEscala?> MinhaLinhaNaEscala(int usuarioId, DateOnly dia) =>
            (await _escalas.Listar(somentePublicadas: true))
                .Where(e => e.Data >= dia)
                .SelectMany(e => e.Linhas.Where(l => l.CondutorId == usuarioId).Select(l => (e.Data, l)))
                .OrderBy(x => x.Data).ThenBy(x => x.l.Saida, StringComparer.Ordinal)
                .Select(x => x.l)
                .FirstOrDefault();

        // "Toco 8t" -> Toco; "Agilix 4t" -> Agilix; o resto -> Truck (igual a tipoDoVeiculo do front).
        private static string TipoDoVeiculo(string texto)
        {
            var t = texto.ToLowerInvariant();
            if (t.Contains("toco")) return "Toco";
            if (t.Contains("agilix")) return "Agilix";
            return "Truck";
        }

        private DateTime MomentoInformado(DateTime? informado, DateTime? minimo)
        {
            var agora = _agoraUtc();
            if (informado == null) return agora;
            var utc = informado.Value.Kind == DateTimeKind.Local ? informado.Value.ToUniversalTime()
                : DateTime.SpecifyKind(informado.Value, DateTimeKind.Utc);
            if (utc > agora.AddMinutes(5) || utc < agora.AddDays(-2)) return agora;
            if (minimo != null && utc < minimo.Value) return minimo.Value;
            return utc;
        }

        private static string Limitar(string texto, int tamanho) =>
            texto.Length <= tamanho ? texto : texto[..tamanho];
    }
}
