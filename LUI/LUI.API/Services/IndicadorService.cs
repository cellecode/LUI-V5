using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Repositories;
using LUI.API.Utilitarios;

namespace LUI.API.Services
{
    public class IndicadorService : IIndicadorService
    {
        private readonly ICustoRepository _custos;
        private readonly IHorasExtrasRepository _horasExtras;
        private readonly IJornadaRepository _jornadas;
        private readonly IVeiculoRepository _frota;

        public IndicadorService(ICustoRepository custos, IHorasExtrasRepository horasExtras,
            IJornadaRepository jornadas, IVeiculoRepository frota)
        {
            _custos = custos;
            _horasExtras = horasExtras;
            _jornadas = jornadas;
            _frota = frota;
        }

        // =============== produtividade ===============

        public async Task<List<IndicadorMensalDTO>> Produtividade() =>
            CalcularProdutividade(
                await _jornadas.ResumoViagens(),
                await _custos.Listar(),
                await _frota.Listar(null, null));

        // Um item por mes (horario de Brasilia) que tem viagem ou custo registrado.
        // Toneladas: soma do peso informado pelos motoristas no checklist de retorno.
        // Horas: soma da duracao das viagens. Avarias e custo: registro da administracao.
        // Frota ativa: placas que fizeram viagem no mes. Total: ativas + veiculos parados
        // ou em manutencao na Status da frota (registrados ate o fim do mes) que nao rodaram.
        public static List<IndicadorMensalDTO> CalcularProdutividade(
            List<Viagem> viagens, List<RegistroCustoMensal> custos, List<VeiculoManutencao> frota)
        {
            static string MesDe(DateTime utc) => HorarioBrasilia.Local(utc).ToString("yyyy-MM", CultureInfo.InvariantCulture);

            var porMes = viagens.GroupBy(v => MesDe(v.Fim)).ToDictionary(g => g.Key, g => g.ToList());
            var custoPorMes = custos.ToDictionary(c => c.Mes);
            var meses = porMes.Keys.Union(custoPorMes.Keys).OrderBy(m => m, StringComparer.Ordinal);

            return meses.Select(mes =>
            {
                var doMes = porMes.GetValueOrDefault(mes) ?? new List<Viagem>();
                var ativas = doMes.Select(v => v.Placa).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var fimDoMes = DateOnly.ParseExact(mes + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture).AddMonths(1).AddDays(-1);
                var paradas = frota
                    .Where(f => StatusManutencao.EstaAberta(f.Status) && f.RegistradoEm <= fimDoMes && !ativas.Contains(f.Placa))
                    .Select(f => f.Placa)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var custo = custoPorMes.GetValueOrDefault(mes);

                return new IndicadorMensalDTO
                {
                    Mes = mes,
                    Toneladas = Math.Round(doMes.Sum(v => v.PesoColetadoKg) / 1000m, 2),
                    Horas = Math.Round(doMes.Sum(v => (decimal)Math.Max(0, (v.Fim - v.Inicio).TotalHours)), 1),
                    Avarias = custo?.Avarias ?? 0,
                    Custo = custo?.Custo ?? 0,
                    FrotaAtiva = ativas.Count,
                    FrotaTotal = ativas.Count + paradas.Count
                };
            }).ToList();
        }

        // =============== custos e avarias ===============

        public async Task<List<RegistroCustoDTO>> ListarCustos() =>
            (await _custos.Listar()).Select(r => r.ParaDto()).ToList();

        public async Task<RegistroCustoDTO> ObterCusto(string mes) =>
            (await BuscarCustoOuFalhar(ValidarMes(mes))).ParaDto();

        public async Task<RegistroCustoDTO> CriarCusto(CustoCriacaoDTO dto)
        {
            // Um registro por mes: o POST nao sobrescreve, quem quer alterar usa o PUT.
            if (await _custos.BuscarPorMes(dto.Mes) != null)
                throw new ConflitoException($"O mês {dto.Mes} já tem custos registrados. Use PUT para alterar.");

            var registro = new RegistroCustoMensal
            {
                Mes = dto.Mes,
                Avarias = dto.Avarias,
                Custo = Math.Round(dto.Custo, 2),
                AtualizadoEm = DateTime.UtcNow
            };

            await _custos.Adicionar(registro);
            return registro.ParaDto();
        }

        public async Task<RegistroCustoDTO> SalvarCusto(string mes, CustoEntradaDTO dto)
        {
            ValidarMes(mes);

            var registro = await _custos.BuscarPorMes(mes);
            var novo = registro == null;
            registro ??= new RegistroCustoMensal { Mes = mes };

            registro.Avarias = dto.Avarias;
            registro.Custo = Math.Round(dto.Custo, 2);
            registro.AtualizadoEm = DateTime.UtcNow;

            if (novo) await _custos.Adicionar(registro);
            else await _custos.Salvar();

            return registro.ParaDto();
        }

        public async Task RemoverCusto(string mes) =>
            await _custos.Remover(await BuscarCustoOuFalhar(ValidarMes(mes)));

        // =============== horas extras ===============

        public async Task<List<RegistroHorasExtrasDTO>> ListarHorasExtras() =>
            (await _horasExtras.Listar()).Select(r => r.ParaDto()).ToList();

        public async Task<RegistroHorasExtrasDTO> ObterHorasExtras(string mes) =>
            (await BuscarHorasOuFalhar(ValidarMes(mes))).ParaDto();

        public async Task<RegistroHorasExtrasDTO> CriarHorasExtras(HorasExtrasCriacaoDTO dto)
        {
            if (await _horasExtras.BuscarPorMes(dto.Mes) != null)
                throw new ConflitoException($"O mês {dto.Mes} já tem horas extras registradas. Use PUT para alterar.");

            var registro = new RegistroHorasExtrasMensal
            {
                Mes = dto.Mes,
                AtualizadoEm = DateTime.UtcNow,
                Setores = MontarSetores(dto.Mes, dto.Setores)
            };

            await _horasExtras.Adicionar(registro);   // grava o mes e os setores juntos
            return registro.ParaDto();
        }

        public async Task<RegistroHorasExtrasDTO> SalvarHorasExtras(string mes, HorasExtrasEntradaDTO dto)
        {
            ValidarMes(mes);
            var setores = MontarSetores(mes, dto.Setores);

            var registro = await _horasExtras.BuscarPorMes(mes);
            if (registro == null)
            {
                registro = new RegistroHorasExtrasMensal { Mes = mes, AtualizadoEm = DateTime.UtcNow, Setores = setores };
                await _horasExtras.Adicionar(registro);
            }
            else
            {
                await _horasExtras.SubstituirSetores(registro, setores);
            }

            return registro.ParaDto();
        }

        public async Task RemoverHorasExtras(string mes) =>
            await _horasExtras.Remover(await BuscarHorasOuFalhar(ValidarMes(mes)));

        // =============== auxiliares ===============

        // O mes que vem na rota nao passa pelas DataAnnotations, entao e conferido aqui.
        private static string ValidarMes(string mes)
        {
            if (!Datas.MesEhValido(mes))
                throw new RegraNegocioException("Mês inválido. Use o formato aaaa-mm, por exemplo 2026-03.");
            return mes;
        }

        private async Task<RegistroCustoMensal> BuscarCustoOuFalhar(string mes) =>
            await _custos.BuscarPorMes(mes) ?? throw new NaoEncontradoException($"Não há custos registrados em {mes}.");

        private async Task<RegistroHorasExtrasMensal> BuscarHorasOuFalhar(string mes) =>
            await _horasExtras.BuscarPorMes(mes) ?? throw new NaoEncontradoException($"Não há horas extras registradas em {mes}.");

        // Converte { "Centro": 48 } em linhas HoraExtraSetor. O banco ignora maiusculas nos nomes
        // ("Centro" e "centro" colidiriam no indice unico), entao a repeticao e barrada aqui, com mensagem clara.
        private static List<HoraExtraSetor> MontarSetores(string mes, Dictionary<string, decimal> origem)
        {
            var setores = origem
                .Select(par => new HoraExtraSetor { Mes = mes, Setor = par.Key.Trim(), Horas = Math.Round(par.Value, 2) })
                .ToList();

            var repetido = setores
                .GroupBy(s => s.Setor, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1);
            if (repetido != null)
                throw new RegraNegocioException($"O setor {repetido.Key} aparece mais de uma vez.");

            return setores;
        }
    }
}
