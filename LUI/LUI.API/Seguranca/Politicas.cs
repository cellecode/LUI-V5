using LUI.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace LUI.API.Seguranca
{
    // Politicas de acesso por perfil. Uso: [Authorize(Policy = Politicas.Administrador)]
    public static class Politicas
    {
        public const string Motorista = "Motorista";
        public const string AgenteTrafego = "AgenteTrafego";
        public const string Administrador = "Administrador";
        public const string TrafegoOuAdministrador = "TrafegoOuAdministrador";

        public static void Registrar(AuthorizationOptions opcoes)
        {
            opcoes.AddPolicy(Motorista, p => p.RequireRole(Perfis.Motorista));
            opcoes.AddPolicy(AgenteTrafego, p => p.RequireRole(Perfis.AgenteTrafego));
            opcoes.AddPolicy(Administrador, p => p.RequireRole(Perfis.Administrador));
            opcoes.AddPolicy(TrafegoOuAdministrador,
                p => p.RequireRole(Perfis.AgenteTrafego, Perfis.Administrador));
        }
    }
}
