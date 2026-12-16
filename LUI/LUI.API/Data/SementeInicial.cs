using LUI.API.Models;
using Microsoft.AspNetCore.Identity;

namespace LUI.API.Data
{
    // Cria o primeiro administrador quando o banco esta vazio.
    // Sem isso ninguem conseguiria entrar para cadastrar os demais usuarios.
    public static class SementeInicial
    {
        public static void Aplicar(AppDbContext db, IConfiguration configuracao)
        {
            if (db.Usuarios.Any()) return;

            var senha = configuracao["Admin:SenhaInicial"];
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new InvalidOperationException(
                    "Banco sem usuarios e Admin:SenhaInicial nao configurada. " +
                    "Defina Admin:SenhaInicial (appsettings) ou a variavel Admin__SenhaInicial (producao).");
            }

            var admin = new Usuario
            {
                Matricula = configuracao["Admin:Matricula"] ?? "admin",
                Nome = "Administrador",
                Perfil = Perfis.Administrador,
                Cargo = Perfis.Rotulo(Perfis.Administrador),
                PrimeiroAcesso = false,   // a senha ja vem definida pela configuracao
                Ativo = true
            };
            admin.SenhaHash = new PasswordHasher<Usuario>().HashPassword(admin, senha);

            db.Usuarios.Add(admin);
            db.SaveChanges();
        }
    }
}
