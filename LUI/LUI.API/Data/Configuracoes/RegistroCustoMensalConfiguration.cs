using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class RegistroCustoMensalConfiguration : IEntityTypeConfiguration<RegistroCustoMensal>
    {
        public void Configure(EntityTypeBuilder<RegistroCustoMensal> e)
        {
            e.ToTable("registros_custo_mensal");

            // O mes e a chave primaria: um registro por mes, garantido pelo banco.
            e.HasKey(r => r.Mes);
            e.Property(r => r.Mes).HasMaxLength(7);
            e.Property(r => r.Custo).HasPrecision(12, 2);
        }
    }
}
