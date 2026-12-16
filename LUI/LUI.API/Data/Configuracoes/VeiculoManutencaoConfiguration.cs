using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class VeiculoManutencaoConfiguration : IEntityTypeConfiguration<VeiculoManutencao>
    {
        public void Configure(EntityTypeBuilder<VeiculoManutencao> e)
        {
            e.ToTable("veiculos_manutencao");

            e.Property(v => v.Placa).HasMaxLength(7).IsRequired();
            e.Property(v => v.Equipamento).HasMaxLength(120).IsRequired();
            e.Property(v => v.Defeito).HasMaxLength(500).IsRequired();
            e.Property(v => v.Gravidade).HasMaxLength(10).IsRequired();
            e.Property(v => v.Status).HasMaxLength(10).IsRequired();

            // Indice comum (nao unico): a mesma placa pode ter ocorrencias resolvidas antigas.
            // A regra "uma ocorrencia aberta por placa" fica no FrotaService.
            e.HasIndex(v => v.Placa);
        }
    }
}
