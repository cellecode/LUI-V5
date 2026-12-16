using LUI.API.Utilitarios;
using Xunit;

namespace LUI.Tests
{
    public class DocumentosTests
    {
        [Theory]
        [InlineData("529.982.247-25")]
        [InlineData("52998224725")]
        public void Cpf_valido_e_aceito(string cpf) => Assert.True(Cpf.EhValido(cpf));

        [Theory]
        [InlineData("111.111.111-11")]    // todos iguais
        [InlineData("529.982.247-24")]    // digito verificador errado
        [InlineData("123")]
        [InlineData("")]
        public void Cpf_invalido_e_recusado(string cpf) => Assert.False(Cpf.EhValido(cpf));

        [Fact]
        public void Cpf_e_mascarado_mostrando_so_os_dois_ultimos_digitos() =>
            Assert.Equal("***.***.***-25", Cpf.Mascarar("529.982.247-25"));

        [Fact]
        public void Cnpj_valido_e_aceito() => Assert.True(Cnpj.EhValido("11.222.333/0001-81"));

        [Fact]
        public void Cnpj_com_digito_errado_e_recusado() => Assert.False(Cnpj.EhValido("11.222.333/0001-80"));
    }
}
