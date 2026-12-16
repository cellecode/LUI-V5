using LUI.API.Models;
using LUI.API.Services;
using Xunit;

namespace LUI.Tests
{
    public class SenhaServiceTests
    {
        private readonly SenhaService _service = new();

        private static Usuario NovoFuncionario() => new()
        {
            Matricula = "1001",
            Nome = "Maria",
            Cpf = "52998224725",
            PrimeiroAcesso = true,
            SenhaHash = string.Empty
        };

        [Theory]
        [InlineData("52998224725")]
        [InlineData("529.982.247-25")]
        public void No_primeiro_acesso_o_cpf_e_a_senha(string digitado) =>
            Assert.True(_service.Confere(NovoFuncionario(), digitado));

        [Fact]
        public void No_primeiro_acesso_senha_errada_e_recusada() =>
            Assert.False(_service.Confere(NovoFuncionario(), "outra-coisa"));

        [Fact]
        public void Depois_da_troca_vale_a_nova_senha_e_o_cpf_deixa_de_valer()
        {
            var usuario = NovoFuncionario();
            const string nova = "Minh@ Senh4 com espaço e ação ✓";

            usuario.SenhaHash = _service.GerarHash(usuario, nova);
            usuario.PrimeiroAcesso = false;

            Assert.True(_service.Confere(usuario, nova));
            Assert.False(_service.Confere(usuario, "52998224725"));
        }

        [Fact]
        public void O_hash_nunca_e_igual_a_senha()
        {
            var usuario = NovoFuncionario();
            Assert.NotEqual("Abc12345", _service.GerarHash(usuario, "Abc12345"));
        }
    }
}
