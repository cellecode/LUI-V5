using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class EscalaConfiguration : IEntityTypeConfiguration<Escala>
    {
        public void Configure(EntityTypeBuilder<Escala> e)
        {
            e.ToTable("escalas");

            e.Property(x => x.Turno).HasMaxLength(12).IsRequired();
            e.Property(x => x.Status).HasMaxLength(12).IsRequired();

            // Escala 1:N Linhas. Apagar a escala apaga as linhas (cascata).
            e.HasMany(x => x.Linhas)
             .WithOne()
             .HasForeignKey(l => l.EscalaId)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("fk_escala_linhas_escala");
        }
    }

    public class LinhaEscalaConfiguration : IEntityTypeConfiguration<LinhaEscala>
    {
        public void Configure(EntityTypeBuilder<LinhaEscala> e)
        {
            e.ToTable("escala_linhas");

            e.Property(l => l.Fiscal).HasMaxLength(120).IsRequired();
            e.Property(l => l.Condutor).HasMaxLength(120).IsRequired();

            // Linha -> motorista pela chave. Restrict: um motorista escalado nao pode sumir
            // do banco (o caminho e desativar o acesso).
            e.HasOne(l => l.CondutorUsuario)
             .WithMany()
             .HasForeignKey(l => l.CondutorId)
             .OnDelete(DeleteBehavior.Restrict)
             .HasConstraintName("fk_escala_linhas_condutor");
            e.Property(l => l.Placa).HasMaxLength(10).IsRequired();
            e.Property(l => l.TipoVeiculo).HasMaxLength(40).IsRequired();
            e.Property(l => l.Setor).HasMaxLength(120).IsRequired();
            e.Property(l => l.Destinacao).HasMaxLength(120).IsRequired();
            e.Property(l => l.Saida).HasMaxLength(5).IsRequired();
            e.Property(l => l.Chegada).HasMaxLength(5).IsRequired();
            e.Property(l => l.Peso1).HasPrecision(10, 2);
            e.Property(l => l.Peso2).HasPrecision(10, 2);
        }
    }
}
