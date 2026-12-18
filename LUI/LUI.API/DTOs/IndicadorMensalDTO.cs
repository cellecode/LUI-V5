namespace LUI.API.DTOs
{
    // Produtividade de um mes (GET /api/indicadores/produtividade); IndicadorMensal em models.ts.
    public class IndicadorMensalDTO
    {
        public string Mes { get; set; } = string.Empty;   // yyyy-MM
        public decimal Toneladas { get; set; }
        public decimal Horas { get; set; }
        public int Avarias { get; set; }
        public decimal Custo { get; set; }
        public int FrotaAtiva { get; set; }
        public int FrotaTotal { get; set; }
    }
}
