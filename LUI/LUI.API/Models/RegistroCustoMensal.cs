namespace LUI.API.Models
{
    // Avarias e custo de manutencao de um mes. A chave e o proprio mes ("yyyy-MM"):
    // por isso nao pode existir dois registros do mesmo mes.
    public class RegistroCustoMensal
    {
        public string Mes { get; set; } = string.Empty;
        public int Avarias { get; set; }
        public decimal Custo { get; set; }
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    }
}
