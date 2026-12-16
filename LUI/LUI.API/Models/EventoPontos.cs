namespace LUI.API.Models
{
    // Pontos ganhos por uma acao (EventoPontos em models.ts). O ranking do mes e a soma dos eventos do mes;
    // o XP do usuario (nivel) e a soma de todos. A Chave e unica: a mesma acao nunca pontua duas vezes.
    public class EventoPontos
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Setor { get; set; } = string.Empty;      // motoristas | trafego
        public string Regra { get; set; } = string.Empty;      // tarefa-setor, tarefa-gestor...
        public int Pontos { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Chave { get; set; } = string.Empty;      // ex.: "tarefa:12", "tarefa-adm:3"
        public DateTime Em { get; set; } = DateTime.UtcNow;
    }

    // Regras do ranking "Melhores do mes". Os valores sao os mesmos de REGRAS_PONTOS em front/src/app/core/data/pontuacao.ts:
    // mudar aqui exige mudar la (e vice-versa).
    public static class RegrasPontos
    {
        public const string SetorMotoristas = "motoristas";
        public const string SetorTrafego = "trafego";

        public const string JornadaConcluida = "jornada-concluida";
        public const string SaidaNoHorario = "saida-no-horario";
        public const string RetornoNoHorario = "retorno-no-horario";
        public const string RetornoSemNovoDefeito = "retorno-sem-novo-defeito";
        public const string TarefaSetor = "tarefa-setor";
        public const string TarefaGestor = "tarefa-gestor";
        public const string ChamadoAcidente = "chamado-acidente";

        public record Regra(string Codigo, string Setor, int Pontos, string Titulo);

        public static readonly Regra[] Todas =
        {
            new(JornadaConcluida, SetorMotoristas, 200, "Concluir a jornada operacional"),
            new(SaidaNoHorario, SetorMotoristas, 100, "Sair da garagem no tempo esperado"),
            new(RetornoNoHorario, SetorMotoristas, 50, "Voltar para a garagem no horário previsto"),
            new(RetornoSemNovoDefeito, SetorMotoristas, 20, "Ser cuidadoso: trazer o carro para a garagem sem um novo defeito"),
            new(TarefaSetor, SetorTrafego, 100, "Concluir tarefa do setor"),
            new(TarefaGestor, SetorTrafego, 300, "Concluir tarefa do gestor"),
            new(ChamadoAcidente, SetorTrafego, 200, "Atender chamado de acidente"),
        };

        // Acoes que contam como "tarefa concluida" nas estatisticas do perfil.
        public static readonly string[] Tarefas = { TarefaSetor, TarefaGestor, JornadaConcluida };

        // XP necessario para subir cada nivel.
        public const int XpPorNivel = 500;

        public static Regra Buscar(string codigo) =>
            Todas.FirstOrDefault(r => r.Codigo == codigo) ?? throw new ArgumentException($"Regra desconhecida: {codigo}");

        public static string? SetorDoPerfil(string perfil) => perfil switch
        {
            Perfis.Motorista => SetorMotoristas,
            Perfis.AgenteTrafego => SetorTrafego,
            _ => null
        };

        public static string PerfilDoSetor(string setor) =>
            setor == SetorMotoristas ? Perfis.Motorista : Perfis.AgenteTrafego;
    }
}
