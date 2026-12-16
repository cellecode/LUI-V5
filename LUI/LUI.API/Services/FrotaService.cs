using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    public class FrotaService : IFrotaService
    {
        private readonly IVeiculoRepository _repository;

        public FrotaService(IVeiculoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VeiculoDTO>> Listar(string? busca, string? gravidade, string? status)
        {
            // Filtro com valor inventado e erro do cliente: avisa em vez de devolver lista vazia.
            if (!string.IsNullOrWhiteSpace(gravidade) && !GravidadeDefeito.Todas.Contains(gravidade))
                throw new RegraNegocioException("Gravidade inválida. Use grave, medio ou simples.");
            if (!string.IsNullOrWhiteSpace(status) && !StatusManutencao.Todos.Contains(status))
                throw new RegraNegocioException("Status inválido. Use pendente, analise ou resolvido.");

            var lista = await _repository.Listar(busca, gravidade, status);
            return lista.Select(v => v.ParaDto()).ToList();
        }

        public async Task<VeiculoDTO> Obter(int id) =>
            (await BuscarOuFalhar(id)).ParaDto();

        public async Task<VeiculoDTO> Registrar(VeiculoEntradaDTO dto)
        {
            var placa = Placa.Normalizar(dto.Placa);
            await GarantirSemOcorrenciaAberta(placa, ignorarId: null);

            var veiculo = new VeiculoManutencao
            {
                Placa = placa,
                Equipamento = dto.Equipamento.Trim(),
                Defeito = dto.Defeito.Trim(),
                Gravidade = dto.Gravidade,
                Status = StatusManutencao.Pendente,      // toda ocorrencia nasce pendente
                RegistradoEm = Datas.LerDia(dto.RegistradoEm)
            };

            await _repository.Adicionar(veiculo);
            return veiculo.ParaDto();
        }

        public async Task<VeiculoDTO> Atualizar(int id, VeiculoEntradaDTO dto)
        {
            var veiculo = await BuscarOuFalhar(id);
            var placa = Placa.Normalizar(dto.Placa);

            // Uma ocorrencia ja resolvida pode ter qualquer placa; uma aberta nao pode colidir com outra aberta.
            if (StatusManutencao.EstaAberta(veiculo.Status))
                await GarantirSemOcorrenciaAberta(placa, ignorarId: id);

            veiculo.Placa = placa;
            veiculo.Equipamento = dto.Equipamento.Trim();
            veiculo.Defeito = dto.Defeito.Trim();
            veiculo.Gravidade = dto.Gravidade;
            veiculo.RegistradoEm = Datas.LerDia(dto.RegistradoEm);

            await _repository.Salvar();
            return veiculo.ParaDto();
        }

        public async Task<VeiculoDTO> MudarStatus(int id, string status)
        {
            var veiculo = await BuscarOuFalhar(id);

            // Reabrir uma ocorrencia resolvida conta como abrir uma nova para a placa.
            var estaReabrindo = !StatusManutencao.EstaAberta(veiculo.Status) && StatusManutencao.EstaAberta(status);
            if (estaReabrindo)
                await GarantirSemOcorrenciaAberta(veiculo.Placa, ignorarId: id);

            veiculo.Status = status;
            await _repository.Salvar();
            return veiculo.ParaDto();
        }

        // PATCH parcial: aplica so o que veio. Os campos da ocorrencia passam pelas mesmas regras
        // do PUT e o status pelas do MudarStatus (inclusive a de reabrir).
        public async Task<VeiculoDTO> Alterar(int id, VeiculoParcialDTO dto)
        {
            var veiculo = await BuscarOuFalhar(id);

            var mudouCampos = dto.Placa != null || dto.Equipamento != null || dto.Defeito != null
                              || dto.Gravidade != null || dto.RegistradoEm != null;

            if (dto.Status != null && !StatusManutencao.Todos.Contains(dto.Status))
                throw new RegraNegocioException("Status inválido. Use pendente, analise ou resolvido.");

            if (mudouCampos)
            {
                var entrada = new VeiculoEntradaDTO
                {
                    Placa = dto.Placa ?? veiculo.Placa,
                    Equipamento = dto.Equipamento ?? veiculo.Equipamento,
                    Defeito = dto.Defeito ?? veiculo.Defeito,
                    Gravidade = dto.Gravidade ?? veiculo.Gravidade,
                    RegistradoEm = dto.RegistradoEm ?? veiculo.RegistradoEm.ToString("yyyy-MM-dd")
                };
                ValidarEntrada(entrada);
                await Atualizar(id, entrada);
            }

            if (dto.Status != null)
                await MudarStatus(id, dto.Status);

            return veiculo.ParaDto();
        }

        public async Task Remover(int id) =>
            await _repository.Remover(await BuscarOuFalhar(id));

        // No PUT o ASP.NET valida o DTO; no PATCH os campos sao opcionais, entao as mesmas regras sao conferidas aqui.
        private static void ValidarEntrada(VeiculoEntradaDTO e)
        {
            if (!Placa.EhValida(e.Placa))
                throw new RegraNegocioException("Placa inválida. Use ABC1234 ou ABC1D23.");
            if (string.IsNullOrWhiteSpace(e.Equipamento) || e.Equipamento.Length > 120)
                throw new RegraNegocioException("O equipamento é obrigatório e deve ter no máximo 120 caracteres.");
            if (string.IsNullOrWhiteSpace(e.Defeito) || e.Defeito.Length > 500)
                throw new RegraNegocioException("O defeito é obrigatório e deve ter no máximo 500 caracteres.");
            if (!GravidadeDefeito.Todas.Contains(e.Gravidade))
                throw new RegraNegocioException("Gravidade inválida. Use grave, medio ou simples.");
            if (!Datas.TentarLerDia(e.RegistradoEm, out _))
                throw new RegraNegocioException("Data inválida. Use o formato aaaa-mm-dd.");
        }

        // ---------------- auxiliares ----------------

        private async Task<VeiculoManutencao> BuscarOuFalhar(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Ocorrência não encontrada.");

        // Regra do documento: uma placa nao tem duas ocorrencias abertas ao mesmo tempo.
        private async Task GarantirSemOcorrenciaAberta(string placa, int? ignorarId)
        {
            if (await _repository.ExisteOcorrenciaAberta(placa, ignorarId))
                throw new ConflitoException($"A placa {placa} já tem uma ocorrência aberta.");
        }
    }
}
