using LUI.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LUI.API.Data.Configuracoes
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> e)
        {
            e.ToTable("usuarios");

            e.Property(u => u.Matricula).HasMaxLength(20).IsRequired();
            e.Property(u => u.Nome).HasMaxLength(120).IsRequired();
            e.Property(u => u.SenhaHash).HasMaxLength(255).IsRequired();
            e.Property(u => u.Perfil).HasMaxLength(20).IsRequired();
            e.Property(u => u.Cargo).HasMaxLength(80);
            e.Property(u => u.FotoUrl).HasColumnType("text");   // URL ou imagem reduzida em data URL
            e.Property(u => u.Cpf).HasMaxLength(11);

            // Matricula unica: e o "login" do sistema.
            e.HasIndex(u => u.Matricula).IsUnique();
            // CPF unico. O PostgreSQL aceita varios NULL num indice unico (o admin da semente).
            e.HasIndex(u => u.Cpf).IsUnique();
        }
    }
}
