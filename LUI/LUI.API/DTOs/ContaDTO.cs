using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LUI.API.DTOs
{
    // PATCH /api/usuarios/me: o proprio usuario muda nome e/ou foto. So o que vier no JSON muda:
    // a tela manda { nome } ao salvar o nome e { foto } ao trocar ou remover a foto.
    public class AtualizarPerfilDTO
    {
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres")]
        public string? Nome { get; set; }

        private string? _foto;

        // O setter so roda quando o campo vem no JSON; assim "foto": null (remover)
        // e diferente de campo ausente (nao mexer na foto).
        [StringLength(300000, ErrorMessage = "A foto é grande demais. Reduza a imagem e tente de novo")]
        public string? Foto
        {
            get => _foto;
            set { _foto = value; FotoInformada = true; }
        }

        [JsonIgnore]
        public bool FotoInformada { get; private set; }
    }

    // POST /api/usuarios/me/senha
    // A nova senha aceita qualquer caractere (letras, numeros, simbolos, espacos, acentos, emojis).
    // A unica regra e o tamanho; a API nunca apara nem altera o texto digitado.
    public class AlterarSenhaDTO
    {
        [Required(ErrorMessage = "A senha atual é obrigatória")]
        [StringLength(128, ErrorMessage = "A senha atual deve ter no máximo 128 caracteres")]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nova senha é obrigatória")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "A nova senha deve ter de 8 a 128 caracteres")]
        public string NovaSenha { get; set; } = string.Empty;
    }
}
