using LUI.API.Data;
using Microsoft.EntityFrameworkCore;

namespace LUI.API.Configuracao
{
    public static class AplicacaoExtensions
    {
        // Ao subir: aplica as migrations (cria/atualiza as tabelas) e cria o primeiro administrador.
        public static WebApplication AplicarMigrationsESemente(this WebApplication app)
        {
            using var escopo = app.Services.CreateScope();
            var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.Migrate();
            SementeInicial.Aplicar(db, app.Configuration);

            return app;
        }

        // GET /health: 200 so se o banco responder (o Render usa esta rota como verificacao de saude).
        public static WebApplication MapearSaude(this WebApplication app)
        {
            app.MapGet("/health", async (AppDbContext db) =>
            {
                var bancoOk = await db.Database.CanConnectAsync();
                var corpo = new
                {
                    status = bancoOk ? "online" : "banco indisponivel",
                    sistema = "LUI - Limpeza Urbana Inteligente",
                    ambiente = app.Environment.EnvironmentName,
                    horarioUtc = DateTime.UtcNow
                };
                return bancoOk ? Results.Ok(corpo) : Results.Json(corpo, statusCode: 503);
            }).AllowAnonymous();

            return app;
        }
    }
}
