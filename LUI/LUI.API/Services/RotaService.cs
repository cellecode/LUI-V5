using System.Globalization;
using System.Text;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    public class RotaService : IRotaService
    {
        private readonly IRotaRepository _repository;

        public RotaService(IRotaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RotaDTO>> Listar() =>
            (await _repository.Listar()).Select(ParaDto).ToList();

        public async Task<RotaDTO> Obter(int id) => ParaDto(await BuscarOuFalhar(id));

        public async Task<RotaDTO> Criar(RotaEntradaDTO dto)
        {
            var rota = new Rota();
            await Aplicar(rota, dto, ignorarId: null);
            await _repository.Adicionar(rota);
            return ParaDto(rota);
        }

        // PUT: substitui nome, setor e todos os pontos.
        public async Task<RotaDTO> Atualizar(int id, RotaEntradaDTO dto)
        {
            var rota = await BuscarOuFalhar(id);
            await Aplicar(rota, dto, ignorarId: id);
            await _repository.Salvar();
            return ParaDto(rota);
        }

        public async Task Remover(int id) => await _repository.Remover(await BuscarOuFalhar(id));

        public async Task<List<PontoColetaDTO>> PontosDaRota(string rotaOuSetor)
        {
            var chave = Normalizar(rotaOuSetor);
            if (chave.Length == 0) return new();

            var rotas = await _repository.Listar();
            // Primeiro pelo nome da rota; senao, pelo setor.
            var rota = rotas.FirstOrDefault(r => Normalizar(r.Nome) == chave)
                       ?? rotas.OrderBy(r => r.Id).FirstOrDefault(r => Normalizar(r.Setor) == chave);

            return rota?.Pontos.OrderBy(p => p.Ordem).Select((p, i) => new PontoColetaDTO
            {
                Id = i + 1,
                Nome = p.Nome.Length > 0 ? p.Nome : $"Ponto {i + 1}",
                Rua = p.Endereco
            }).ToList() ?? new();
        }

        private async Task Aplicar(Rota rota, RotaEntradaDTO dto, int? ignorarId)
        {
            var nome = dto.Nome.Trim();
            var setor = dto.Setor.Trim();
            if (nome.Length == 0) throw new RegraNegocioException("O nome da rota é obrigatório.");
            if (setor.Length == 0) throw new RegraNegocioException("O setor é obrigatório.");
            if (await _repository.ExisteNome(nome, ignorarId))
                throw new ConflitoException($"Já existe uma rota chamada \"{nome}\".");

            // Linhas totalmente vazias sao ignoradas; as demais precisam do bairro e da rua da cacamba.
            var pontos = new List<PontoRota>();
            for (var i = 0; i < dto.Pontos.Count; i++)
            {
                var p = dto.Pontos[i];
                var bairro = (p.Nome ?? string.Empty).Trim();
                var rua = (p.Endereco ?? string.Empty).Trim();
                if (bairro.Length == 0 && rua.Length == 0) continue;
                if (bairro.Length == 0) throw new RegraNegocioException($"Ponto {i + 1}: informe o bairro.");
                if (rua.Length == 0) throw new RegraNegocioException($"Ponto {i + 1}: informe a rua da caçamba.");

                pontos.Add(new PontoRota { Ordem = pontos.Count, Nome = bairro, Endereco = rua });
            }

            rota.Nome = nome;
            rota.Setor = setor;
            rota.AtualizadaEm = DateTime.UtcNow;
            rota.Pontos.Clear();
            rota.Pontos.AddRange(pontos);
        }

        private static RotaDTO ParaDto(Rota r) => new()
        {
            Id = r.Id,
            Nome = r.Nome,
            Setor = r.Setor,
            AtualizadaEm = DateTime.SpecifyKind(r.AtualizadaEm, DateTimeKind.Utc),
            Pontos = r.Pontos.OrderBy(p => p.Ordem)
                .Select(p => new PontoRotaDTO { Nome = p.Nome, Endereco = p.Endereco }).ToList()
        };

        // "Boca da Mata " -> "boca da mata" (sem acento, minusculas): a escala e digitada a mao.
        private static string Normalizar(string texto)
        {
            var semAcento = new string(texto.Trim().Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
            return string.Join(' ', semAcento.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        private async Task<Rota> BuscarOuFalhar(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Rota não encontrada.");
    }
}
