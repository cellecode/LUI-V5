using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class OperacaoConfiguration : IEntityTypeConfiguration<Operacao>
    {
        public void Configure(EntityTypeBuilder<Operacao> e)
        {
            e.ToTable("operacoes");
            e.Property(o => o.Id).HasMaxLength(60);
            e.Property(o => o.Motorista).HasMaxLength(120).IsRequired();
            e.Property(o => o.MatriculaMotorista).HasMaxLength(20).IsRequired();
            e.Property(o => o.Placa).HasMaxLength(10).IsRequired();
            e.Property(o => o.TipoVeiculo).HasMaxLength(10).IsRequired();
            e.Property(o => o.Rota).HasMaxLength(120).IsRequired();
            e.Property(o => o.Horario).HasMaxLength(5).IsRequired();
            e.Property(o => o.HorarioRetorno).HasMaxLength(5).IsRequired();
            e.Property(o => o.Status).HasMaxLength(10).IsRequired();
            e.Property(o => o.Alerta).HasMaxLength(10);
            e.Property(o => o.PontosColetaJson).HasColumnType("longtext").IsRequired();
            e.HasIndex(o => new { o.UsuarioId, o.Status });

            e.HasOne<Usuario>().WithMany().HasForeignKey(o => o.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_operacoes_usuario");
        }
    }

    public class ViagemConfiguration : IEntityTypeConfiguration<Viagem>
    {
        public void Configure(EntityTypeBuilder<Viagem> e)
        {
            e.ToTable("viagens");
            e.Property(v => v.Id).HasMaxLength(60);
            e.Property(v => v.OperacaoId).HasMaxLength(60).IsRequired();
            e.HasIndex(v => v.OperacaoId).IsUnique();          // uma viagem por jornada
            e.Property(v => v.Motorista).HasMaxLength(120).IsRequired();
            e.Property(v => v.MatriculaMotorista).HasMaxLength(20).IsRequired();
            e.Property(v => v.Placa).HasMaxLength(10).IsRequired();
            e.Property(v => v.TipoVeiculo).HasMaxLength(10).IsRequired();
            e.Property(v => v.Local).HasMaxLength(120).IsRequired();
            e.Property(v => v.Rota).HasMaxLength(120).IsRequired();
            e.Property(v => v.DistanciaKm).HasPrecision(10, 2);
            e.Property(v => v.PesoColetadoKg).HasPrecision(12, 2);
            e.Property(v => v.Observacoes).HasMaxLength(4000).IsRequired();
            e.Property(v => v.ComprovanteBafometro).HasMaxLength(200).IsRequired();
            e.Property(v => v.ChecklistJson).HasColumnType("longtext").IsRequired();
            e.Property(v => v.ObservacoesChecklistJson).HasColumnType("longtext").IsRequired();
            e.Property(v => v.RequerimentoJson).HasColumnType("longtext");
            e.Property(v => v.AgentesJson).HasColumnType("longtext").IsRequired();
            e.Property(v => v.FotosJson).HasColumnType("longtext").IsRequired();   // fotos da cacamba em data URL
            e.Property(v => v.GanhosJson).HasColumnType("longtext").IsRequired();
            e.HasIndex(v => new { v.UsuarioId, v.Fim });

            e.HasOne<Usuario>().WithMany().HasForeignKey(v => v.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade).HasConstraintName("fk_viagens_usuario");
        }
    }
}
