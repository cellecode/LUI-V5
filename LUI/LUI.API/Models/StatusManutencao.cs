namespace LUI.API.Models
{
    // Etapas da ocorrencia na frota (StatusManutencao em models.ts)
    public static class StatusManutencao
    {
        public const string Pendente = "pendente";
        public const string Analise = "analise";
        public const string Resolvido = "resolvido";

        public static readonly string[] Todos = { Pendente, Analise, Resolvido };

        // "Aberta" e qualquer ocorrencia que ainda nao foi resolvida.
        public static bool EstaAberta(string status) => status != Resolvido;
    }
}
