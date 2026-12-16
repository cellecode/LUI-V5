namespace LUI.API.Utilitarios
{
    public static class Cnpj
    {
        private static readonly int[] Pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        private static readonly int[] Pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        public static string SomenteDigitos(string? texto) =>
            new((texto ?? string.Empty).Where(char.IsDigit).ToArray());

        public static bool EhValido(string? texto)
        {
            var cnpj = SomenteDigitos(texto);
            if (cnpj.Length != 14) return false;
            if (cnpj.Distinct().Count() == 1) return false;

            return cnpj[12] - '0' == Digito(cnpj, Pesos1)
                && cnpj[13] - '0' == Digito(cnpj, Pesos2);
        }

        private static int Digito(string cnpj, int[] pesos)
        {
            var soma = 0;
            for (var i = 0; i < pesos.Length; i++)
                soma += (cnpj[i] - '0') * pesos[i];

            var resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }
    }
}
