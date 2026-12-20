using LUI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Data
{
    public class AppDbContext : DbContext
    {
        // As datas sao gravadas sem fuso (o DataUtcConverter garante UTC), como antes no MySQL.
        // Sem esta opcao, o Npgsql recusa DateTime que nao seja UTC.
        static AppDbContext() => AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Cada DbSet vira uma tabela no PostgreSQL
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<VeiculoManutencao> Veiculos { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<TarefaAdministracao> TarefasAdministracao { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Escala> Escalas { get; set; }
        public DbSet<EventoPontos> EventosPontos { get; set; }
        public DbSet<Operacao> Operacoes { get; set; }
        public DbSet<Viagem> Viagens { get; set; }
        public DbSet<Rota> Rotas { get; set; }
        public DbSet<PontoRota> PontosRota { get; set; }
        public DbSet<LinhaEscala> LinhasEscala { get; set; }
        public DbSet<RegistroCustoMensal> RegistrosCusto { get; set; }
        public DbSet<RegistroHorasExtrasMensal> RegistrosHorasExtras { get; set; }
        public DbSet<HoraExtraSetor> HorasExtrasSetor { get; set; }
        public DbSet<AlertaMotorista> AlertasMotorista { get; set; }
        public DbSet<ConversaChat> ConversasChat { get; set; }
        public DbSet<MensagemChat> MensagensChat { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Le todas as classes IEntityTypeConfiguration da pasta Data/Configuracoes
            // (indices unicos, tamanhos e regras de exclusao de cada tabela).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Toda propriedade DateTime passa pelo conversor UTC.
            configurationBuilder.Properties<DateTime>().HaveConversion<DataUtcConverter>();
        }
    }
}
