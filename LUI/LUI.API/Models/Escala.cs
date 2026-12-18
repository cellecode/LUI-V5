namespace LUI.API.Models
{
    // Escala operacional de um dia e turno, montada pelo agente de trafego (Escala em models.ts).
    // Os veiculos escalados ficam na tabela filha LinhaEscala.
    public class Escala
    {
        public int Id { get; set; }
        public DateOnly Data { get; set; }
        public string Turno { get; set; } = TurnoEscala.Diurno;
        public string Status { get; set; } = StatusEscala.Rascunho;
        public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
        public DateTime? PublicadaEm { get; set; }
        public List<LinhaEscala> Linhas { get; set; } = new();
    }

    // Um veiculo escalado (uma linha da tabela da escala).
    public class LinhaEscala
    {
        public int Id { get; set; }
        public int EscalaId { get; set; }
        public int Ordem { get; set; }                       // posicao da linha na tabela
        public string Fiscal { get; set; } = string.Empty;

        // O condutor e um motorista cadastrado, ligado pela chave (usuarios.Id).
        // Condutor guarda o nome do momento em que a linha foi salva; a API sempre
        // devolve o nome atual do cadastro (CondutorUsuario.Nome). O texto so e usado
        // em linhas antigas que nao puderam ser ligadas a um motorista.
        public int? CondutorId { get; set; }
        public Usuario? CondutorUsuario { get; set; }
        public string Condutor { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string Destinacao { get; set; } = string.Empty;
        public string Saida { get; set; } = string.Empty;    // "HH:mm"
        public string Chegada { get; set; } = string.Empty;  // "HH:mm"
        public decimal? Peso1 { get; set; }
        public decimal? Peso2 { get; set; }
    }

    public static class StatusEscala
    {
        public const string Rascunho = "rascunho";
        public const string Publicada = "publicada";

        public static readonly string[] Todos = { Rascunho, Publicada };
    }

    public static class TurnoEscala
    {
        public const string Diurno = "Diurno";
        public const string Vespertino = "Vespertino";
        public const string Noturno = "Noturno";

        public static readonly string[] Todos = { Diurno, Vespertino, Noturno };
    }
}
