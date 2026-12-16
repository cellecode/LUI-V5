using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class RegistroHorasExtrasMensalConfiguration : IEntityTypeConfiguration<RegistroHorasExtrasMensal>
    {
        public void Configure(EntityTypeBuilder<RegistroHorasExtrasMensal> e)
        {
            e.ToTable("registros_horas_extras_mensal");

            e.HasKey(r => r.Mes);
            e.Property(r => r.Mes).HasMaxLength(7);

            // Mes 1:N Setores. Apagar o mes apaga as linhas de setor (cascata).
            e.HasMany(r => r.Setores)
             .WithOne()
             .HasForeignKey(s => s.Mes)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("fk_horas_extras_setor_mes");
        }
    }
}
