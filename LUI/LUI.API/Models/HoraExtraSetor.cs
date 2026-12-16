namespace LUI.API.Models
{
    // Horas extras de UM setor em UM mes. Apagar o mes apaga estas linhas (cascata).
    public class HoraExtraSetor
    {
        public int Id { get; set; }
        public string Mes { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public decimal Horas { get; set; }
    }
}
