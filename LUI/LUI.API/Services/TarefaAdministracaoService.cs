using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    public class TarefaAdministracaoService : ITarefaAdministracaoService
    {
        private readonly ITarefaAdministracaoRepository _repository;
        private readonly IPontuacaoService _pontuacao;

        public TarefaAdministracaoService(ITarefaAdministracaoRepository repository, IPontuacaoService pontuacao)
        {
            _repository = repository;
            _pontuacao = pontuacao;
        }

        public async Task<List<TarefaAdministracaoDTO>> Listar() =>
            (await _repository.Listar()).Select(t => t.ParaDto()).ToList();

        public async Task<TarefaAdministracaoDTO> Obter(int id) =>
            (await BuscarOuFalhar(id)).ParaDto();

        public async Task<TarefaAdministracaoDTO> Criar(NovaTarefaAdministracaoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new RegraNegocioException("O nome da tarefa é obrigatório.");

            var tarefa = new TarefaAdministracao
            {
                Nome = dto.Nome.Trim(),
                Prazo = LerPrazo(dto.Prazo),
                Observacao = dto.Observacao?.Trim() ?? string.Empty,
                Prioridade = dto.Prioridade,
                Status = StatusTarefaAdministracao.Solicitadas,   // toda tarefa nasce em "Solicitadas"
                CriadaEm = DateTime.UtcNow
            };

            await _repository.Adicionar(tarefa);
            return tarefa.ParaDto();
        }

        // Administrador: so muda a prioridade. Agente de trafego: so status e "enviado via".
        public async Task<TarefaAdministracaoDTO> Alterar(int id, TarefaAdministracaoParcialDTO dto, string perfil, string nomeUsuario, int usuarioId)
        {
            var tarefa = await BuscarOuFalhar(id);
            var ehAdministrador = perfil == Perfis.Administrador;

            if (dto.Prioridade != null)
            {
                if (!ehAdministrador)
                    throw new AcessoNegadoException("Só o administrador pode mudar a prioridade.");
                if (!PrioridadeTarefaAdministracao.Todos.Contains(dto.Prioridade))
                    throw new RegraNegocioException("Prioridade inválida. Use Imediata, Urgente ou Pouco urgente.");
                tarefa.Prioridade = dto.Prioridade;
            }

            var mudouAndamento = dto.Status != null || dto.EnviadoViaInformado || dto.Responsavel != null;
            if (mudouAndamento)
            {
                if (ehAdministrador)
                    throw new AcessoNegadoException("Só o agente de tráfego pode mudar o andamento da tarefa.");

                if (dto.Responsavel != null)
                {
                    if (string.IsNullOrWhiteSpace(dto.Responsavel) || dto.Responsavel.Trim().Length > 60)
                        throw new RegraNegocioException("O responsável é obrigatório e deve ter no máximo 60 caracteres.");
                    tarefa.Responsavel = dto.Responsavel.Trim();
                }

                if (dto.Status != null)
                {
                    if (!StatusTarefaAdministracao.Todos.Contains(dto.Status))
                        throw new RegraNegocioException("Status inválido. Use Solicitadas, Em andamento ou Concluídas.");
                    tarefa.Status = dto.Status;
                }

                if (dto.EnviadoViaInformado)
                {
                    if (dto.EnviadoVia != null && !CanalEnvio.Todos.Contains(dto.EnviadoVia))
                        throw new RegraNegocioException("Canal inválido. Use email ou whatsapp.");
                    tarefa.EnviadoVia = dto.EnviadoVia;
                }

                if (tarefa.Status == StatusTarefaAdministracao.Concluidas && tarefa.EnviadoVia == null)
                    throw new RegraNegocioException("Informe por onde a tarefa foi enviada antes de concluir.");

                tarefa.FeitoPor = nomeUsuario;
                tarefa.AtualizadaEm = DateTime.UtcNow;
            }

            await _repository.Salvar();

            // O agente que conclui a tarefa do gestor ganha os pontos (uma vez por tarefa).
            if (mudouAndamento && tarefa.Status == StatusTarefaAdministracao.Concluidas)
                await _pontuacao.Conceder(usuarioId, RegrasPontos.TarefaGestor, $"tarefa-adm:{tarefa.Id}");

            return tarefa.ParaDto();
        }

        public async Task<List<PrioridadeDTO>> ListarComoPrioridades() =>
            (await _repository.Listar()).Select(t => t.ParaPrioridadeDto()).ToList();

        // Traduz o PATCH do quadro de prioridades e reaproveita as mesmas regras do Alterar.
        public async Task<PrioridadeDTO> AlterarComoPrioridade(int id, PrioridadeParcialDTO dto, string perfil, string nomeUsuario, int usuarioId)
        {
            var parcial = new TarefaAdministracaoParcialDTO { Responsavel = dto.Responsavel };

            if (dto.StatusEnvio != null)
                parcial.Status = PrioridadeMapeamento.StatusDaTarefa(dto.StatusEnvio)
                    ?? throw new RegraNegocioException("Status inválido. Use pendente, em-andamento ou concluido.");

            if (dto.EntregueViaInformado) parcial.EnviadoVia = dto.EntregueVia;

            await Alterar(id, parcial, perfil, nomeUsuario, usuarioId);
            return (await BuscarOuFalhar(id)).ParaPrioridadeDto();
        }

        // O front envia o prazo como "dd/mm/aaaa"; aceita tambem "aaaa-mm-dd".
        private static DateOnly LerPrazo(string? texto)
        {
            string[] formatos = { "dd/MM/yyyy", "yyyy-MM-dd" };
            if (!DateOnly.TryParseExact(texto?.Trim(), formatos, CultureInfo.InvariantCulture, DateTimeStyles.None, out var prazo))
                throw new RegraNegocioException("Prazo inválido. Use o formato dd/mm/aaaa.");
            return prazo;
        }

        private async Task<TarefaAdministracao> BuscarOuFalhar(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Tarefa não encontrada.");
    }
}
