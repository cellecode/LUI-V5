namespace LUI.API.DTOs
{
    // GET /api/usuarios/me/estatisticas (EstatisticasUsuario em models.ts)
    public class EstatisticasDTO
    {
        public int TarefasSemanais { get; set; }   // tarefas/jornadas concluidas nesta semana (seg a dom)
        public int Pontuacao { get; set; }         // pontos do mes (os mesmos do ranking)
        public List<ConquistaDTO> Conquistas { get; set; } = new();
    }

    public class ConquistaDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Icone { get; set; } = string.Empty;   // nome de icone do catalogo do front (src/app/icones/catalogo.ts)
        public string Cor { get; set; } = string.Empty;
    }

    // GET /api/ranking/{setor} (RankingMes em models.ts)
    public class RankingMesDTO
    {
        public string Setor { get; set; } = string.Empty;
        public string Mes { get; set; } = string.Empty;    // "2026-12"
        public List<PosicaoRankingDTO> Itens { get; set; } = new();
    }

    public class PosicaoRankingDTO
    {
        public int Posicao { get; set; }
        public string Matricula { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Foto { get; set; }
        public int Pontos { get; set; }
        public int PontosHoje { get; set; }
        public DateTime? AlcancouEm { get; set; }
        public bool Eu { get; set; }
    }
}
