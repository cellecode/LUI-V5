using System.Globalization;
using System.Text.RegularExpressions;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    public class EscalaService : IEscalaService
    {
        private static readonly Regex Hora = new(@"^([01]\d|2[0-3]):[0-5]\d$", RegexOptions.Compiled);
        private readonly IEscalaRepository _repository;

        public EscalaService(IEscalaRepository repository)
        {
            _repository = repository;
        }

        // O motorista so enxerga escalas publicadas (rascunho e trabalho interno do trafego).
        public async Task<List<EscalaDTO>> Listar(string perfil) =>
            (await _repository.Listar(perfil == Perfis.Motorista)).Select(e => e.ParaDto()).ToList();

        public async Task<EscalaDTO> Obter(int id, string perfil)
        {
            var escala = await BuscarOuFalhar(id);
            if (perfil == Perfis.Motorista && escala.Status != StatusEscala.Publicada)
                throw new NaoEncontradoException("Escala não encontrada.");
            return escala.ParaDto();
        }

        public async Task<EscalaDTO> Criar(EscalaEntradaDTO dto)
        {
            var escala = new Escala { CriadaEm = DateTime.UtcNow };
            Aplicar(escala, dto);

            await _repository.Adicionar(escala);
            return escala.ParaDto();
        }

        // PUT: substitui data, turno, status e todas as linhas.
        public async Task<EscalaDTO> Atualizar(int id, EscalaEntradaDTO dto)
        {
            var escala = await BuscarOuFalhar(id);
            Aplicar(escala, dto);

            await _repository.Salvar();
            return escala.ParaDto();
        }

        public async Task Remover(int id) =>
            await _repository.Remover(await BuscarOuFalhar(id));

        private static void Aplicar(Escala escala, EscalaEntradaDTO dto)
        {
            if (!Datas.TentarLerDia(dto.Data, out var data))
                throw new RegraNegocioException("Data inválida. Use o formato aaaa-mm-dd.");
            if (!TurnoEscala.Todos.Contains(dto.Turno))
                throw new RegraNegocioException("Turno inválido. Use Diurno, Vespertino ou Noturno.");
            if (!StatusEscala.Todos.Contains(dto.Status))
                throw new RegraNegocioException("Status inválido. Use rascunho ou publicada.");

            // Linhas sem condutor e sem placa sao ignoradas (como diz a tela).
            var linhas = dto.Linhas
                .Select((l, i) => LerLinha(l, i))
                .Where(l => l.Condutor.Length > 0 || l.Placa.Length > 0)
                .ToList();

            for (var i = 0; i < linhas.Count; i++) linhas[i].Ordem = i;

            if (dto.Status == StatusEscala.Publicada)
            {
                if (linhas.Count == 0)
                    throw new RegraNegocioException("Inclua ao menos um veículo com condutor e placa para publicar.");
                if (linhas.Any(l => l.Condutor.Length == 0 || l.Placa.Length == 0))
                    throw new RegraNegocioException("Todas as linhas preenchidas precisam de condutor e placa para publicar.");
            }

            escala.Data = data;
            escala.Turno = dto.Turno;

            // Guarda quando foi publicada pela primeira vez; voltar a rascunho limpa.
            if (dto.Status == StatusEscala.Publicada)
                escala.PublicadaEm ??= DateTime.UtcNow;
            else
                escala.PublicadaEm = null;
            escala.Status = dto.Status;

            escala.Linhas.Clear();
            escala.Linhas.AddRange(linhas);
        }

        private static LinhaEscala LerLinha(LinhaEscalaDTO l, int indice)
        {
            var numero = indice + 1;
            var placa = (l.Placa ?? string.Empty).Trim().ToUpperInvariant();
            if (placa.Length > 0 && !Placa.EhValida(placa))
                throw new RegraNegocioException($"Linha {numero}: placa inválida. Use o formato ABC-1234 ou ABC1D23.");

            var saida = (l.Saida ?? string.Empty).Trim();
            var chegada = (l.Chegada ?? string.Empty).Trim();
            if ((saida.Length > 0 && !Hora.IsMatch(saida)) || (chegada.Length > 0 && !Hora.IsMatch(chegada)))
                throw new RegraNegocioException($"Linha {numero}: horário inválido. Use HH:mm.");

            return new LinhaEscala
            {
                Fiscal = (l.Fiscal ?? string.Empty).Trim(),
                Condutor = (l.Condutor ?? string.Empty).Trim(),
                Placa = placa,
                TipoVeiculo = (l.TipoVeiculo ?? string.Empty).Trim(),
                Setor = (l.Setor ?? string.Empty).Trim(),
                Destinacao = (l.Destinacao ?? string.Empty).Trim(),
                Saida = saida,
                Chegada = chegada,
                Peso1 = l.Peso1,
                Peso2 = l.Peso2
            };
        }

        private async Task<Escala> BuscarOuFalhar(int id) =>
            await _repository.BuscarPorId(id) ?? throw new NaoEncontradoException("Escala não encontrada.");
    }
}
