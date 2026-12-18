using System.ComponentModel.DataAnnotations;

namespace LUI.API.DTOs
{
    // Conversa e Mensagem em models.ts. O id da conversa e o id do motorista.
    public class ConversaDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Motorista { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public bool Online { get; set; }          // motorista com jornada aberta
        public bool Alerta { get; set; }          // alertas agora vao para Notificacoes: sempre false
        public int NaoLidas { get; set; }
        public string UltimaMensagem { get; set; } = string.Empty;
        public string AtualizadaEm { get; set; } = string.Empty;   // ISO 8601, vazio sem mensagens
    }

    public class MensagemDTO
    {
        public string Id { get; set; } = string.Empty;
        public string ConversaId { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;   // "motorista" ou "eu" (setor de trafego)
        public string Texto { get; set; } = string.Empty;
        public DateTime EnviadaEm { get; set; }
    }

    public class NovaMensagemDTO
    {
        [Required(ErrorMessage = "Escreva a mensagem.")]
        [StringLength(1000, ErrorMessage = "A mensagem deve ter no máximo 1000 caracteres")]
        public string Texto { get; set; } = string.Empty;
    }

    // POST /api/conversas: abre a conversa com um motorista (pela matricula ou pelo nome).
    public class AbrirConversaDTO
    {
        [StringLength(20)]
        public string? Matricula { get; set; }

        [StringLength(120)]
        public string? Motorista { get; set; }
    }
}
