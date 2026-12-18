namespace LUI.API.Models
{
    // Quem escreveu a mensagem: o motorista ou o setor de trafego (a equipe toda).
    public static class AutorChat
    {
        public const string Motorista = "motorista";
        public const string Trafego = "trafego";
    }

    // Uma conversa por motorista com o setor de trafego. A chave e o id do motorista.
    public class ConversaChat
    {
        public int MotoristaId { get; set; }
        public DateTime AtualizadaEm { get; set; }
        public string UltimaMensagem { get; set; } = string.Empty;
        // Ate quando o trafego leu (mensagens do motorista depois disso contam como nao lidas).
        public DateTime? LidaTrafegoEm { get; set; }
    }

    public class MensagemChat
    {
        public int Id { get; set; }
        public int MotoristaId { get; set; }
        public string Autor { get; set; } = AutorChat.Motorista;
        public int AutorId { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime EnviadaEm { get; set; }
    }
}
