using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class RotaConfiguration : IEntityTypeConfiguration<Rota>
    {
        public void Configure(EntityTypeBuilder<Rota> e)
        {
            e.ToTable("rotas");
            e.Property(r => r.Nome).HasMaxLength(120).IsRequired();
            e.Property(r => r.Setor).HasMaxLength(120).IsRequired();
            e.HasIndex(r => r.Nome).IsUnique();

            // Rota 1:N Pontos. Apagar a rota apaga os pontos (cascata).
            e.HasMany(r => r.Pontos)
             .WithOne()
             .HasForeignKey(p => p.RotaId)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("fk_rota_pontos_rota");
        }
    }

    public class PontoRotaConfiguration : IEntityTypeConfiguration<PontoRota>
    {
        public void Configure(EntityTypeBuilder<PontoRota> e)
        {
            e.ToTable("rota_pontos");
            e.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            e.Property(p => p.Endereco).HasMaxLength(200).IsRequired();
        }
    }
}
