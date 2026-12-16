namespace LUI.API.Models
{
    // Horas extras de um mes. As horas de cada setor ficam na tabela filha HoraExtraSetor.
    public class RegistroHorasExtrasMensal
    {
        public string Mes { get; set; } = string.Empty;       // "yyyy-MM" (chave)
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

        public List<HoraExtraSetor> Setores { get; set; } = new();
    }
}
