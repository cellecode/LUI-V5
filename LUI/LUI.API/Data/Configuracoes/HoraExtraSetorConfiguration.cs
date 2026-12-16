using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class HoraExtraSetorConfiguration : IEntityTypeConfiguration<HoraExtraSetor>
    {
        public void Configure(EntityTypeBuilder<HoraExtraSetor> e)
        {
            e.ToTable("horas_extras_setor");

            e.Property(h => h.Mes).HasMaxLength(7).IsRequired();
            e.Property(h => h.Setor).HasMaxLength(60).IsRequired();
            e.Property(h => h.Horas).HasPrecision(9, 2);

            // Um setor aparece uma unica vez em cada mes.
            e.HasIndex(h => new { h.Mes, h.Setor }).IsUnique();
        }
    }
}
