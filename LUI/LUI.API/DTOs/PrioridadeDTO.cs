namespace LUI.API.DTOs
{
    // "Prioridades do gestor" (Prioridade em models.ts): as mesmas tarefas da administracao,
    // vistas pelo inicio do trafego com outros nomes de campo e valores.
    public class PrioridadeDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;  // observacao do gestor ao enviar a tarefa
        public string Responsavel { get; set; } = string.Empty;
        public string Prazo { get; set; } = string.Empty;        // "2026-03-15"
        public string Nivel { get; set; } = string.Empty;        // imediato | urgente | pouco-urgente
        public string? EntregueVia { get; set; }                 // email | whatsapp | null
        public string StatusEnvio { get; set; } = string.Empty;  // pendente | em-andamento | concluido
    }

    // PATCH /api/prioridades/{id}: so o que mudou.
    public class PrioridadeParcialDTO
    {
        public string? Responsavel { get; set; }
        public string? StatusEnvio { get; set; }

        private string? _entregueVia;

        // "entregueVia": null limpa o canal; campo ausente nao mexe.
        public string? EntregueVia
        {
            get => _entregueVia;
            set { _entregueVia = value; EntregueViaInformado = true; }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool EntregueViaInformado { get; private set; }
    }
}
