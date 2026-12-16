using System.ComponentModel.DataAnnotations;
using LUI.API.Models;
using LUI.API.Validacoes;

namespace LUI.API.DTOs
{
    // Saida: o que a tela de funcionarios mostra. O CPF ja sai mascarado.
    public class FuncionarioDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public bool Ativo { get; set; }
    }

    // Entrada do cadastro (POST /api/funcionarios). Nao tem senha: o funcionario a cria no primeiro acesso.
    public class NovoFuncionarioDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A matrícula é obrigatória")]
        [StringLength(20, ErrorMessage = "A matrícula deve ter no máximo 20 caracteres")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório")]
        [CpfValido]
        public string Cpf { get; set; } = string.Empty;

        [Required(ErrorMessage = "O setor é obrigatório")]
        [AllowedValues(Perfis.Motorista, Perfis.AgenteTrafego,
            ErrorMessage = "Setor inválido. Use motorista ou agente-trafego.")]
        public string Setor { get; set; } = string.Empty;
    }

    // Entrada da edicao (PUT /api/funcionarios/{id}). O CPF nao muda: ele e a senha provisoria.
    public class AtualizarFuncionarioDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A matrícula é obrigatória")]
        [StringLength(20, ErrorMessage = "A matrícula deve ter no máximo 20 caracteres")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "O setor é obrigatório")]
        [AllowedValues(Perfis.Motorista, Perfis.AgenteTrafego,
            ErrorMessage = "Setor inválido. Use motorista ou agente-trafego.")]
        public string Setor { get; set; } = string.Empty;
    }

    // Entrada do PATCH que libera ou bloqueia o acesso.
    public class AtivoDTO
    {
        public bool Ativo { get; set; }
    }
}
