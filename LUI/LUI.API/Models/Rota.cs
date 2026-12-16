namespace LUI.API.Models
{
    // Rota de coleta cadastrada pelo trafego. Os pontos de coleta (bairro e rua da cacamba)
    // ficam na tabela filha PontoRota. Na jornada, o motorista recebe os pontos da rota cujo
    // nome ou setor e o "Setor" da linha dele na escala.
    public class Rota
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public DateTime AtualizadaEm { get; set; } = DateTime.UtcNow;
        public List<PontoRota> Pontos { get; set; } = new();
    }

    public class PontoRota
    {
        public int Id { get; set; }
        public int RotaId { get; set; }
        public int Ordem { get; set; }                         // ordem de passagem na rota
        public string Nome { get; set; } = string.Empty;       // bairro
        public string Endereco { get; set; } = string.Empty;   // rua onde fica a cacamba
    }
}
