namespace LUI.API.DTOs
{
    // Espelha o tipo Usuario do front (models.ts). Nunca leva senha, hash ou CPF.
    public class UsuarioSessaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string? Foto { get; set; }

        // Nivel e XP calculados a partir dos pontos ganhos (Usuario.Xp).
        public int Nivel { get; set; } = 1;
        public int Xp { get; set; } = 0;                 // XP dentro do nivel atual
        public int XpProximoNivel { get; set; } = 500;   // XP necessario para o proximo nivel

        // Novo em relacao ao front: avisa que o funcionario precisa trocar a senha.
        public bool PrimeiroAcesso { get; set; }
    }

    // Espelha o tipo Sessao do front: { token, expiraEm, usuario }
    public class SessaoDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraEm { get; set; }   // UTC, sai em ISO 8601
        public UsuarioSessaoDTO Usuario { get; set; } = new();
    }
}
