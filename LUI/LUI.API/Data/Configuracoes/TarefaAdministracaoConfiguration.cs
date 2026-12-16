using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class TarefaAdministracaoConfiguration : IEntityTypeConfiguration<TarefaAdministracao>
    {
        public void Configure(EntityTypeBuilder<TarefaAdministracao> e)
        {
            e.ToTable("tarefas_administracao");

            e.Property(t => t.Nome).HasMaxLength(150).IsRequired();
            e.Property(t => t.Observacao).HasMaxLength(1000).IsRequired();
            e.Property(t => t.Responsavel).HasMaxLength(60).IsRequired();
            e.Property(t => t.Prioridade).HasMaxLength(20).IsRequired();
            e.Property(t => t.Status).HasMaxLength(20).IsRequired();
            e.Property(t => t.EnviadoVia).HasMaxLength(10);
            e.Property(t => t.FeitoPor).HasMaxLength(120).IsRequired();
        }
    }
}
