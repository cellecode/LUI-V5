namespace LUI.API.Utilitarios
{
    // Tudo sobre CPF num lugar so: limpar, validar e mascarar.
    public static class Cpf
    {
        public static string SomenteDigitos(string? texto) =>
            new((texto ?? string.Empty).Where(char.IsDigit).ToArray());

        public static bool EhValido(string? texto)
        {
            var cpf = SomenteDigitos(texto);
            if (cpf.Length != 11) return false;
            if (cpf.Distinct().Count() == 1) return false;   // 111.111.111-11 passaria na conta

            return cpf[9] - '0' == DigitoVerificador(cpf, 9)
                && cpf[10] - '0' == DigitoVerificador(cpf, 10);
        }

        // 123.456.789-09 -> ***.***.***-09 (o app nunca recebe o numero completo)
        public static string Mascarar(string? texto)
        {
            var cpf = SomenteDigitos(texto);
            return cpf.Length == 11 ? $"***.***.***-{cpf[9..]}" : string.Empty;
        }

        private static int DigitoVerificador(string cpf, int quantidade)
        {
            var soma = 0;
            for (var i = 0; i < quantidade; i++)
                soma += (cpf[i] - '0') * (quantidade + 1 - i);

            var resto = soma * 10 % 11;
            return resto == 10 ? 0 : resto;
        }
    }
}
