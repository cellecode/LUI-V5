namespace LUI.API.Seguranca
{
    // Nomes das informacoes que vao dentro do token JWT. Centralizados aqui para que
    // quem gera o token e quem le o token usem exatamente o mesmo texto.
    public static class NomesDeClaims
    {
        public const string Id = "sub";
        public const string Nome = "nome";
        public const string Matricula = "matricula";
        public const string Perfil = "role";
        public const string VersaoToken = "vt";
        public const string PrimeiroAcesso = "primeiro_acesso";
    }
}
