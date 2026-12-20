using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _repository;
        private readonly IPontuacaoService _pontuacao;

        public TarefaService(ITarefaRepository repository, IPontuacaoService pontuacao)
        {
            _repository = repository;
            _pontuacao = pontuacao;
        }

        public async Task<List<TarefaDTO>> Listar(string? status)
        {
            if (!string.IsNullOrWhiteSpace(status) && !StatusTarefa.Todos.Contains(status))
                throw new RegraNegocioException("Status inválido. Use pendente, progresso ou concluido.");

            return (await _repository.Listar(status)).Select(t => t.ParaDto()).ToList();
        }

        public async Task<TarefaDTO> Obter(int id) =>
            (await BuscarOuFalhar(id)).ParaDto();

        public async Task<TarefaDTO> Criar(TarefaEntradaDTO dto)
        {
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo.Trim(),
                Responsavel = dto.Responsavel.Trim(),
                Prazo = Datas.LerDia(dto.Prazo),
                Status = StatusTarefa.Pendente,      // toda tarefa nasce na primeira coluna
                CriadaEm = DateTime.UtcNow
            };

            await _repository.Adicionar(tarefa);
            return tarefa.ParaDto();
        }

        public async Task<TarefaDTO> Atualizar(int id, TarefaEntradaDTO dto)
        {
            var tarefa = await BuscarOuFalhar(id);

            tarefa.Titulo = dto.Titulo.Trim();
            tarefa.Responsavel = dto.Responsavel.Trim();
            tarefa.Prazo = Datas.LerDia(dto.Prazo);

            await _repository.Salvar();
            return tarefa.ParaDto();
        }

        public async Task<TarefaDTO> MudarStatus(int id, string status)
        {
            var tarefa = await BuscarOuFalhar(id);
            GarantirStatusEditavel(tarefa, status);
            tarefa.Status = status;

            await _repository.Salvar();
            return tarefa.ParaDto();
        }

        // PATCH parcial: aplica so o que veio (status ao arrastar no quadro, ou os campos editados).
        public async Task<TarefaDTO> Alterar(int id, TarefaParcialDTO dto, int usuarioId)
        {
            var tarefa = await BuscarOuFalhar(id);

            if (dto.Titulo != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Titulo) || dto.Titulo.Length > 150)
                    throw new RegraNegocioException("O título é obrigatório e deve ter no máximo 150 caracteres.");
                tarefa.Titulo = dto.Titulo.Trim();
            }

            if (dto.Responsavel != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Responsavel) || dto.Responsavel.Length > 120)
                    throw new RegraNegocioException("O responsável é obrigatório e deve ter no máximo 120 caracteres.");
                tarefa.Responsavel = dto.Responsavel.Trim();
            }

            if (dto.Prazo != null)
            {
                if (!Datas.TentarLerDia(dto.Prazo, out var prazo))
                    throw new RegraNegocioException("Data inválida. Use o formato aaaa-mm-dd.");
                tarefa.Prazo = prazo;
            }

            if (dto.Status != null)
            {
                if (!StatusTarefa.Todos.Contains(dto.Status))
                    throw new RegraNegocioException("Status inválido. Use pendente, progresso ou concluido.");
                GarantirStatusEditavel(tarefa, dto.Status);
                tarefa.Status = dto.Status;
            }

            await _repository.Salvar();

            // Quem move a tarefa para "Concluido" ganha os pontos (uma vez por tarefa).
            if (tarefa.Status == StatusTarefa.Concluido)
                await _pontuacao.Conceder(usuarioId, RegrasPontos.TarefaSetor, $"tarefa:{tarefa.Id}");

            return tarefa.ParaDto();
        }

        // Tarefa concluida nao volta para outra coluna.
        private static void GarantirStatusEditavel(Tarefa tarefa, string novoStatus)
        {
            if (tarefa.Status == StatusTarefa.Concluido && novoStatus != StatusTarefa.Concluido)
                throw new RegraNegocioException("Tarefa concluída não pode mudar de status.");
        }

        public async Task Remover(int id) =>
            await _repository.Remover(await BuscarOuFalhar(id));

        private async Task<Tarefa> BuscarOuFalhar(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Tarefa não encontrada.");
    }
}
