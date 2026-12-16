using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> e)
        {
            e.ToTable("empresa");

            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            e.Property(x => x.Cnpj).HasMaxLength(14).IsRequired();
            e.Property(x => x.Logo).HasColumnType("longtext");   // imagem reduzida em data URL
            e.Property(x => x.Endereco).HasMaxLength(160).IsRequired();
            e.Property(x => x.Telefone).HasMaxLength(30).IsRequired();
            e.Property(x => x.Email).HasMaxLength(120).IsRequired();
        }
    }
}
