using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class TarefaConfiguration : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> e)
        {
            e.ToTable("tarefas");

            e.Property(t => t.Titulo).HasMaxLength(150).IsRequired();
            e.Property(t => t.Responsavel).HasMaxLength(120).IsRequired();
            e.Property(t => t.Status).HasMaxLength(12).IsRequired();
        }
    }
}
