namespace LUI.API.Models
{
    // Alerta (atraso ou acidente) enviado pelo motorista durante a jornada.
    // Vai para a pagina de notificacoes do trafego; os de acidente tambem vao para a administracao.
    // Nao passa mais pelo chat.
    public class AlertaMotorista
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = AlertaOperacao.Atraso;   // atraso | acidente
        public string OperacaoId { get; set; } = string.Empty;
        public int UsuarioId { get; set; }                          // motorista
        public string Motorista { get; set; } = string.Empty;
        public string MatriculaMotorista { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Rota { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        // O setor de trafego e um so: marcar como lida vale para todos os agentes.
        public bool LidaTrafego { get; set; }
        // So para acidentes: o administrador confirmou ciencia.
        public bool CienteAdministracao { get; set; }
    }
}
