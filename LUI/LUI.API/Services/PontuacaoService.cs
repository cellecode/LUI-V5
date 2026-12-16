using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Services
{
    public class PontuacaoService : IPontuacaoService
    {
        private readonly IPontuacaoRepository _repository;
        private readonly Func<DateTime> _agoraUtc;

        // agoraUtc: so os testes informam (para fixar a data); na API e o relogio do servidor.
        public PontuacaoService(IPontuacaoRepository repository, Func<DateTime>? agoraUtc = null)
        {
            _repository = repository;
            _agoraUtc = agoraUtc ?? (() => DateTime.UtcNow);
        }

        public async Task Conceder(int usuarioId, string regra, string chave)
        {
            if (await _repository.ExisteChave(chave)) return;

            var r = RegrasPontos.Buscar(regra);
            try
            {
                await _repository.Registrar(new EventoPontos
                {
                    UsuarioId = usuarioId,
                    Setor = r.Setor,
                    Regra = r.Codigo,
                    Pontos = r.Pontos,
                    Descricao = r.Titulo,
                    Chave = chave,
                    Em = _agoraUtc()
                });
            }
            catch (DbUpdateException)
            {
                // Dois pedidos ao mesmo tempo: o indice unico da Chave barrou o segundo. Os pontos ja foram dados.
            }
        }

        public async Task<EstatisticasDTO> Estatisticas(int usuarioId, string perfil)
        {
            var eventos = await _repository.ListarDoUsuario(usuarioId);
            var hoje = Local(_agoraUtc()).Date;
            var inicioSemana = hoje.AddDays(-(((int)hoje.DayOfWeek + 6) % 7));   // segunda-feira
            var mes = MesDe(_agoraUtc());

            var tarefas = eventos.Where(e => RegrasPontos.Tarefas.Contains(e.Regra)).ToList();

            var estatisticas = new EstatisticasDTO
            {
                TarefasSemanais = tarefas.Count(e => Local(e.Em).Date >= inicioSemana),
                Pontuacao = eventos.Where(e => MesDe(e.Em) == mes).Sum(e => e.Pontos)
            };

            if (tarefas.Count >= 1)
                estatisticas.Conquistas.Add(Conquista("primeira-tarefa", "Primeira missão", "Concluiu a primeira tarefa.", "Flag", "#34d399"));
            if (tarefas.Count >= 10)
                estatisticas.Conquistas.Add(Conquista("dez-tarefas", "Dez concluídas", "Concluiu 10 tarefas.", "CheckCircle", "#3b82f6"));
            if (eventos.Any(e => e.Regra == RegrasPontos.TarefaGestor))
                estatisticas.Conquistas.Add(Conquista("tarefa-gestor", "Braço direito", "Concluiu uma tarefa do gestor.", "Star", "#f59e0b"));

            var setor = RegrasPontos.SetorDoPerfil(perfil);
            if (setor != null)
            {
                var ranking = await Ranking(setor, usuarioId, perfil);
                var eu = ranking.Itens.FirstOrDefault(i => i.Eu);
                if (eu is { Posicao: 1, Pontos: > 0 })
                    estatisticas.Conquistas.Add(Conquista("lider-mes", "Líder do mês", "Primeiro lugar no ranking do mês.", "Trophy", "#f0c020"));
            }

            return estatisticas;
        }

        public async Task<RankingMesDTO> Ranking(string setor, int usuarioId, string perfil)
        {
            if (setor != RegrasPontos.SetorMotoristas && setor != RegrasPontos.SetorTrafego)
                throw new NaoEncontradoException("Ranking não encontrado. Use motoristas ou trafego.");

            // Cada um ve o ranking do proprio setor; o administrador ve os dois.
            if (perfil != Perfis.Administrador && RegrasPontos.SetorDoPerfil(perfil) != setor)
                throw new AcessoNegadoException("Você só pode ver o ranking do seu setor.");

            var agora = _agoraUtc();
            var (inicioMes, fimMes) = LimitesDoMes(agora);
            var hoje = Local(agora).Date;

            var participantes = await _repository.ListarParticipantes(RegrasPontos.PerfilDoSetor(setor));
            var eventos = await _repository.ListarDoSetor(setor, inicioMes, fimMes);

            var linhas = participantes.Select(p =>
            {
                var meus = eventos.Where(e => e.UsuarioId == p.Id).ToList();
                return new PosicaoRankingDTO
                {
                    Matricula = p.Matricula,
                    Nome = p.Nome,
                    Foto = p.FotoUrl,
                    Pontos = meus.Sum(e => e.Pontos),
                    PontosHoje = meus.Where(e => Local(e.Em).Date == hoje).Sum(e => e.Pontos),
                    AlcancouEm = meus.Count > 0 ? DateTime.SpecifyKind(meus[^1].Em, DateTimeKind.Utc) : null,
                    Eu = p.Id == usuarioId
                };
            })
            // Desempate: com a mesma pontuacao fica na frente quem chegou a ela primeiro.
            .OrderByDescending(l => l.Pontos)
            .ThenBy(l => l.AlcancouEm ?? DateTime.MaxValue)
            .ThenBy(l => l.Nome, StringComparer.Create(new CultureInfo("pt-BR"), true))
            .ToList();

            for (var i = 0; i < linhas.Count; i++) linhas[i].Posicao = i + 1;

            return new RankingMesDTO { Setor = setor, Mes = MesDe(agora), Itens = linhas };
        }

        private static ConquistaDTO Conquista(string id, string titulo, string descricao, string icone, string cor) =>
            new() { Id = id, Titulo = titulo, Descricao = descricao, Icone = icone, Cor = cor };

        // O mes e o dia do ranking seguem o horario de Brasilia, como no app.
        private static DateTime Local(DateTime utc) => HorarioBrasilia.Local(utc);

        private static string MesDe(DateTime utc) => Local(utc).ToString("yyyy-MM", CultureInfo.InvariantCulture);

        // Inicio e fim do mes local, convertidos para UTC (para filtrar no banco).
        private static (DateTime, DateTime) LimitesDoMes(DateTime utc)
        {
            var local = Local(utc);
            var inicio = new DateTime(local.Year, local.Month, 1);
            return (HorarioBrasilia.ParaUtc(inicio), HorarioBrasilia.ParaUtc(inicio.AddMonths(1)));
        }
    }
}
