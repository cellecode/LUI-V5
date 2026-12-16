namespace LUI.API.Models
{
    // Colunas do quadro de tarefas (StatusTarefa em models.ts)
    public static class StatusTarefa
    {
        public const string Pendente = "pendente";
        public const string Progresso = "progresso";
        public const string Concluido = "concluido";

        public static readonly string[] Todos = { Pendente, Progresso, Concluido };
    }
}
