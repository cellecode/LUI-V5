using LUI.API.Models;

namespace LUI.API.Services
{
    public interface ISenhaService
    {
        // Gera o hash (com sal) da senha. A senha pura nunca e guardada.
        string GerarHash(Usuario usuario, string senha);

        // A senha digitada confere com a do usuario? No primeiro acesso vale o CPF.
        bool Confere(Usuario usuario, string senhaDigitada);
    }
}
