using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class EventoPontosConfiguration : IEntityTypeConfiguration<EventoPontos>
    {
        public void Configure(EntityTypeBuilder<EventoPontos> e)
        {
            e.ToTable("eventos_pontos");

            e.Property(x => x.Setor).HasMaxLength(12).IsRequired();
            e.Property(x => x.Regra).HasMaxLength(30).IsRequired();
            e.Property(x => x.Descricao).HasMaxLength(120).IsRequired();
            e.Property(x => x.Chave).HasMaxLength(80).IsRequired();

            // A mesma acao nunca pontua duas vezes.
            e.HasIndex(x => x.Chave).IsUnique();
            e.HasIndex(x => new { x.Setor, x.Em });

            // Apagar o usuario apaga os pontos dele.
            e.HasOne<Usuario>()
             .WithMany()
             .HasForeignKey(x => x.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("fk_eventos_pontos_usuario");
        }
    }
}
