namespace LUI.API.Models
{
    // Os tres perfis do sistema. Sao textos (e nao enum) porque o front usa exatamente
    // estes valores, inclusive o "agente-trafego" com hifen.
    public static class Perfis
    {
        public const string Motorista = "motorista";
        public const string AgenteTrafego = "agente-trafego";
        public const string Administrador = "administrador";

        public static readonly string[] Todos = { Motorista, AgenteTrafego, Administrador };

        // Perfis que o administrador pode cadastrar na tela de funcionarios (o front chama de "setor").
        public static readonly string[] Cadastraveis = { Motorista, AgenteTrafego };

        public static string Rotulo(string perfil) => perfil switch
        {
            Motorista => "Motorista",
            AgenteTrafego => "Agente de tráfego",
            Administrador => "Administrador",
            _ => perfil
        };
    }
}
