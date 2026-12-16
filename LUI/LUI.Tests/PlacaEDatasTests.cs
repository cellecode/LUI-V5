using LUI.API.Utilitarios;
using Xunit;

namespace LUI.Tests
{
    public class PlacaEDatasTests
    {
        [Theory]
        [InlineData("ABC1234")]
        [InlineData("abc-1234")]
        [InlineData("ABC1D23")]
        public void Placa_valida_e_aceita(string placa) => Assert.True(Placa.EhValida(placa));

        [Theory]
        [InlineData("AB12345")]
        [InlineData("ABCD123")]
        [InlineData("")]
        public void Placa_invalida_e_recusada(string placa) => Assert.False(Placa.EhValida(placa));

        [Fact]
        public void Placa_e_normalizada_para_maiusculas_sem_hifen() =>
            Assert.Equal("ABC1D23", Placa.Normalizar(" abc-1d23 "));

        [Theory]
        [InlineData("2026-03", true)]
        [InlineData("2026-12", true)]
        [InlineData("2026-13", false)]
        [InlineData("2026-3", false)]
        [InlineData("03/2026", false)]
        public void Mes_segue_o_formato_aaaa_mm(string mes, bool esperado) =>
            Assert.Equal(esperado, Datas.MesEhValido(mes));

        [Theory]
        [InlineData("2026-03-15", true)]
        [InlineData("2026-02-30", false)]
        [InlineData("15/03/2026", false)]
        public void Dia_segue_o_formato_aaaa_mm_dd(string dia, bool esperado) =>
            Assert.Equal(esperado, Datas.TentarLerDia(dia, out _));
    }
}
