using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class ConversaChatConfiguration : IEntityTypeConfiguration<ConversaChat>
    {
        public void Configure(EntityTypeBuilder<ConversaChat> e)
        {
            e.ToTable("conversas_chat");
            e.HasKey(c => c.MotoristaId);
            e.Property(c => c.MotoristaId).ValueGeneratedNever();
            e.Property(c => c.UltimaMensagem).HasMaxLength(200).IsRequired();

            e.HasOne<Usuario>().WithMany().HasForeignKey(c => c.MotoristaId)
             .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_conversas_chat_motorista");
        }
    }

    public class MensagemChatConfiguration : IEntityTypeConfiguration<MensagemChat>
    {
        public void Configure(EntityTypeBuilder<MensagemChat> e)
        {
            e.ToTable("mensagens_chat");
            e.Property(m => m.Autor).HasMaxLength(10).IsRequired();
            e.Property(m => m.Texto).HasMaxLength(1000).IsRequired();

            // Apagar o motorista apaga a conversa toda.
            e.HasOne<ConversaChat>().WithMany().HasForeignKey(m => m.MotoristaId)
             .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_mensagens_chat_conversa");

            e.HasIndex(m => new { m.MotoristaId, m.EnviadaEm });
        }
    }
}
