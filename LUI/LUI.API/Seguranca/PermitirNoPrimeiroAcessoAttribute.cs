namespace LUI.API.Seguranca
{
    // Marca as poucas rotas que um funcionario em primeiro acesso (ainda com a senha
    // provisoria) pode usar: trocar a senha, ver o proprio perfil e sair.
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class PermitirNoPrimeiroAcessoAttribute : Attribute
    {
    }
}
