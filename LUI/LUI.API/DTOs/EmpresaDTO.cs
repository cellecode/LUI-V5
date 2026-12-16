using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LUI.API.DTOs
{
    // Saida: espelha DadosEmpresa do front. Campos vazios enquanto nao cadastrada.
    public class EmpresaDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    // Entrada do PATCH /api/empresa: so o que mudou. A tela manda os dados do formulario
    // ou so { logo } ao trocar/remover a logo.
    public class EmpresaParcialDTO
    {
        [StringLength(120, ErrorMessage = "O nome da empresa deve ter no máximo 120 caracteres")]
        public string? Nome { get; set; }

        public string? Cnpj { get; set; }

        [StringLength(160, ErrorMessage = "O endereço deve ter no máximo 160 caracteres")]
        public string? Endereco { get; set; }

        [StringLength(30, ErrorMessage = "O telefone deve ter no máximo 30 caracteres")]
        public string? Telefone { get; set; }

        [StringLength(120, ErrorMessage = "O e-mail deve ter no máximo 120 caracteres")]
        public string? Email { get; set; }

        private string? _logo;

        // "logo": null remove a logo; campo ausente nao mexe nela.
        [StringLength(1000000, ErrorMessage = "A logo é grande demais. Reduza a imagem e tente de novo")]
        public string? Logo
        {
            get => _logo;
            set { _logo = value; LogoInformada = true; }
        }

        [JsonIgnore]
        public bool LogoInformada { get; private set; }
    }
}
