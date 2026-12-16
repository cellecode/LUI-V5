using System.ComponentModel.DataAnnotations;

namespace LUI.API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "A matrícula é obrigatória")]
        [StringLength(20, ErrorMessage = "A matrícula deve ter no máximo 20 caracteres")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(128, ErrorMessage = "A senha deve ter no máximo 128 caracteres")]
        public string Senha { get; set; } = string.Empty;
    }
}
