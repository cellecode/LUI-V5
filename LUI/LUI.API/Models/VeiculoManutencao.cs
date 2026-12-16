namespace LUI.API.Models
{
    // Ocorrencia de manutencao de um veiculo da frota.
    public class VeiculoManutencao
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;        // sempre em maiusculas, sem hifen
        public string Equipamento { get; set; } = string.Empty;
        public string Defeito { get; set; } = string.Empty;
        public string Gravidade { get; set; } = GravidadeDefeito.Simples;
        public string Status { get; set; } = StatusManutencao.Pendente;
        public DateOnly RegistradoEm { get; set; }
    }
}
