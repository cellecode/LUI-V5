namespace LUI.API.Models
{
    // Dados da empresa que aparecem no cabecalho dos documentos (DadosEmpresa em models.ts).
    // Existe no maximo um registro; ele nasce no primeiro PATCH do administrador.
    public class Empresa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;     // somente digitos (14)
        public string? Logo { get; set; }                    // data URL reduzida, ou null
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime AtualizadaEm { get; set; } = DateTime.UtcNow;
    }
}
