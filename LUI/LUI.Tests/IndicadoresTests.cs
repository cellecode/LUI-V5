using LUI.API.Models;
using LUI.API.Services;
using Xunit;

namespace LUI.Tests
{
    // Visao geral do gestor: toneladas do mes vem do peso informado pelos motoristas.
    public class IndicadoresTests
    {
        private static Viagem Viagem(string placa, DateTime inicioUtc, double horas, decimal kg) => new()
        {
            Id = Guid.NewGuid().ToString(),
            Placa = placa,
            Inicio = inicioUtc,
            Fim = inicioUtc.AddHours(horas),
            PesoColetadoKg = kg
        };

        [Fact]
        public void Soma_as_toneladas_e_horas_de_cada_mes()
        {
            var viagens = new List<Viagem>
            {
                Viagem("AAA1111", new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc), 6, 8500),
                Viagem("AAA1111", new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc), 5, 7250.5m),
                Viagem("BBB2222", new DateTime(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc), 4.5, 4000),
            };

            var r = IndicadorService.CalcularProdutividade(viagens, new(), new());

            Assert.Equal(new[] { "2026-11", "2026-12" }, r.Select(i => i.Mes));
            Assert.Equal(8.5m, r[0].Toneladas);
            Assert.Equal(11.25m, r[1].Toneladas);   // 7250,5 + 4000 kg
            Assert.Equal(9.5m, r[1].Horas);
            Assert.Equal(2, r[1].FrotaAtiva);
        }

        [Fact]
        public void Mes_segue_o_horario_de_Brasilia()
        {
            // 01/12 01:00 UTC = 30/11 22:00 em Brasilia: conta em novembro.
            var viagens = new List<Viagem> { Viagem("AAA1111", new DateTime(2026, 11, 30, 20, 0, 0, DateTimeKind.Utc), 5, 1000) };

            var r = Assert.Single(IndicadorService.CalcularProdutividade(viagens, new(), new()));
            Assert.Equal("2026-11", r.Mes);
        }

        [Fact]
        public void Junta_custos_e_veiculos_parados_da_frota()
        {
            var viagens = new List<Viagem> { Viagem("AAA1111", new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc), 5, 2000) };
            var custos = new List<RegistroCustoMensal>
            {
                new() { Mes = "2026-12", Avarias = 3, Custo = 1500 },
                new() { Mes = "2026-10", Avarias = 1, Custo = 200 },
            };
            var frota = new List<VeiculoManutencao>
            {
                new() { Placa = "CCC3333", Status = StatusManutencao.Parado, RegistradoEm = new DateOnly(2026, 12, 1) },
                new() { Placa = "DDD4444", Status = StatusManutencao.Resolvido, RegistradoEm = new DateOnly(2026, 12, 1) },
            };

            var r = IndicadorService.CalcularProdutividade(viagens, custos, frota);

            Assert.Equal(new[] { "2026-10", "2026-12" }, r.Select(i => i.Mes));
            Assert.Equal(0m, r[0].Toneladas);           // mes so com custo registrado
            Assert.Equal(3, r[1].Avarias);
            Assert.Equal(1500m, r[1].Custo);
            Assert.Equal(1, r[1].FrotaAtiva);
            Assert.Equal(2, r[1].FrotaTotal);           // o parado conta; o resolvido nao
        }
    }
}
