namespace LUI.API.Models
{
    // Valores exatamente como o front usa (StatusTarefaAdministracao, PrioridadeTarefaAdministracao
    // e CanalEnvio em models.ts), inclusive acentos e espacos.
    public static class StatusTarefaAdministracao
    {
        public const string Solicitadas = "Solicitadas";
        public const string EmAndamento = "Em andamento";
        public const string Concluidas = "Concluídas";

        public static readonly string[] Todos = { Solicitadas, EmAndamento, Concluidas };
    }

    public static class PrioridadeTarefaAdministracao
    {
        public const string Imediata = "Imediata";
        public const string Urgente = "Urgente";
        public const string Secundaria = "Secundária";

        public static readonly string[] Todos = { Imediata, Urgente, Secundaria };
    }

    public static class CanalEnvio
    {
        public const string Email = "email";
        public const string Whatsapp = "whatsapp";

        public static readonly string[] Todos = { Email, Whatsapp };
    }
}
