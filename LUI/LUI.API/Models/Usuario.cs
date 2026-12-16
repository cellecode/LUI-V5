namespace LUI.API.Models
{
    // Quem acessa o sistema: motorista, agente de trafego ou administrador.
    // O front chama de "funcionario" na tela de cadastro, mas e a mesma tabela.
    public class Usuario
    {
        public int Id { get; set; }
        public string Matricula { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;

        // Somente o hash. Nunca existe a senha pura, nem no banco nem em DTO.
        public string SenhaHash { get; set; } = string.Empty;

        // true enquanto o funcionario nao escolheu a propria senha (entra com o CPF)
        public bool PrimeiroAcesso { get; set; } = true;

        // Sobe a cada troca de senha, redefinicao ou desativacao. O token carrega o numero
        // da versao em que foi emitido; se nao bater, a sessao foi revogada.
        public int VersaoToken { get; set; } = 1;

        public string Perfil { get; set; } = Perfis.Motorista;
        public string Cargo { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public int Xp { get; set; }                 // soma de todos os pontos ganhos (define o nivel)

        // 11 digitos, sem mascara. Fica nulo so no administrador criado pela semente.
        public string? Cpf { get; set; }

        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
