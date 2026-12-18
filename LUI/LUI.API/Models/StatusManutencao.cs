namespace LUI.API.Models
{
    // Etapas do veiculo parado na frota (StatusManutencao em models.ts).
    // A frota e para veiculos com grandes estragos, parados por muito tempo.
    public static class StatusManutencao
    {
        public const string Parado = "parado";
        public const string Manutencao = "manutencao";
        public const string Resolvido = "resolvido";

        public static readonly string[] Todos = { Parado, Manutencao, Resolvido };

        // "Aberta" e qualquer ocorrencia que ainda nao foi resolvida.
        public static bool EstaAberta(string status) => status != Resolvido;
    }
}
