namespace LUI.API.Models
{
    // Tarefa do quadro "Demanda do dia" do trafego.
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Responsavel { get; set; } = string.Empty;
        public DateOnly Prazo { get; set; }
        public string Status { get; set; } = StatusTarefa.Pendente;
        public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    }
}
