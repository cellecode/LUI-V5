using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class AlertaMotoristaConfiguration : IEntityTypeConfiguration<AlertaMotorista>
    {
        public void Configure(EntityTypeBuilder<AlertaMotorista> e)
        {
            e.ToTable("alertas_motorista");

            e.Property(a => a.Tipo).HasMaxLength(10).IsRequired();
            e.Property(a => a.OperacaoId).HasMaxLength(60).IsRequired();
            e.Property(a => a.Motorista).HasMaxLength(120).IsRequired();
            e.Property(a => a.MatriculaMotorista).HasMaxLength(20).IsRequired();
            e.Property(a => a.Placa).HasMaxLength(10).IsRequired();
            e.Property(a => a.Rota).HasMaxLength(120).IsRequired();

            e.HasOne<Usuario>().WithMany().HasForeignKey(a => a.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_alertas_motorista_usuario");

            e.HasIndex(a => a.CriadoEm);
            e.HasIndex(a => new { a.OperacaoId, a.Tipo });
        }
    }
}
