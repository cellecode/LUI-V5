namespace LUI.API.Excecoes
{
    // Excecoes proprias: o Service lanca, o TratamentoErrosFilter converte em status HTTP.
    public class NaoEncontradoException : Exception       // -> 404 Not Found
    {
        public NaoEncontradoException(string mensagem) : base(mensagem) { }
    }

    public class RegraNegocioException : Exception        // -> 400 Bad Request
    {
        public RegraNegocioException(string mensagem) : base(mensagem) { }
    }

    public class AcessoNegadoException : Exception        // -> 403 Forbidden
    {
        public AcessoNegadoException(string mensagem) : base(mensagem) { }
    }

    public class ConflitoException : Exception            // -> 409 Conflict
    {
        public ConflitoException(string mensagem) : base(mensagem) { }
    }
}
