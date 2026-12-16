namespace LUI.API.Models
{
    // Valores iguais aos do front (GravidadeDefeito em models.ts)
    public static class GravidadeDefeito
    {
        public const string Grave = "grave";
        public const string Medio = "medio";
        public const string Simples = "simples";

        public static readonly string[] Todas = { Grave, Medio, Simples };
    }
}
