using System.Security.Cryptography;
using System.Text;
using LUI.API.Models;
using LUI.API.Utilitarios;
using Microsoft.AspNetCore.Identity;

namespace LUI.API.Services
{
    // Unico lugar que sabe como a senha e conferida. O login e a troca de senha usam este servico,
    // entao a regra nao fica duplicada.
    public class SenhaService : ISenhaService
    {
        private readonly PasswordHasher<Usuario> _hasher = new();

        public string GerarHash(Usuario usuario, string senha) => _hasher.HashPassword(usuario, senha);

        public bool Confere(Usuario usuario, string senhaDigitada)
        {
            // Primeiro acesso: o funcionario ainda nao tem senha, entra com o CPF (so numeros).
            if (usuario.PrimeiroAcesso)
            {
                if (string.IsNullOrEmpty(usuario.Cpf)) return false;

                var digitada = Cpf.SomenteDigitos(senhaDigitada);
                // Comparacao em tempo constante: nao revela quantos caracteres acertaram.
                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(digitada), Encoding.UTF8.GetBytes(usuario.Cpf));
            }

            if (string.IsNullOrEmpty(usuario.SenhaHash)) return false;

            return _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senhaDigitada)
                != PasswordVerificationResult.Failed;
        }
    }
}
