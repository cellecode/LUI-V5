namespace LUI.API.Models
{
    // Catalogo do checklist de viagem. E o MESMO de front/src/app/core/data/checklist-viagem.ts:
    // o app envia so os ids; a API monta Viagem.checklist com as perguntas daqui.
    public static class ChecklistViagem
    {
        public record Secao(string Titulo, string Etapa, (string Id, string Pergunta)[] Itens);

        public const string Entrada = "entrada";
        public const string Retorno = "retorno";
        private const string Ambas = "ambas";

        public static readonly Secao[] Secoes =
        {
            new("Documentação e segurança", Ambas, new[]
            {
                ("crlv", "CRLV do veículo a bordo"),
                ("extintor", "Extintor de incêndio dentro da validade"),
                ("triangulo", "Triângulo de sinalização"),
                ("cinto", "Cintos de segurança funcionando"),
            }),
            new("Pneus e rodas", Ambas, new[]
            {
                ("calibragem", "Calibragem dos pneus"),
                ("banda-rodagem", "Estado da banda de rodagem"),
                ("estepe", "Estepe em condições de uso"),
                ("porcas-rodas", "Porcas e parafusos das rodas"),
            }),
            new("Iluminação e sinalização", Ambas, new[]
            {
                ("farois", "Faróis"),
                ("lanternas", "Lanternas e luz de freio"),
                ("setas", "Setas"),
                ("giroflex", "Giroflex e alarme sonoro de ré"),
            }),
            new("Mecânica", Ambas, new[]
            {
                ("oleo", "Nível do óleo do motor"),
                ("radiador", "Nível da água do radiador"),
                ("freios", "Freios"),
                ("vazamentos", "Vazamentos aparentes"),
            }),
            new("Equipamento de coleta", Ambas, new[]
            {
                ("compactador", "Compactador / caçamba operando"),
                ("parada-emergencia", "Botões de parada de emergência"),
                ("estribos", "Estribos e alças traseiras"),
            }),
            new("Encerramento da viagem", Retorno, new[]
            {
                ("hodometro", "Hodômetro de chegada registrado"),
                ("limpeza", "Veículo entregue limpo"),
            }),
        };

        // Itens cujo defeito torna a manutencao grave.
        public static readonly HashSet<string> ItensCriticos = new() { "freios", "calibragem", "banda-rodagem", "porcas-rodas" };

        public static readonly Dictionary<string, string> TiposDefeito = new()
        {
            ["mecanica"] = "Mecânica",
            ["eletrica"] = "Elétrica",
            ["hidraulico"] = "Hidráulico",
            ["lataria"] = "Lataria",
            ["outro"] = "Outro",
        };

        public static IEnumerable<Secao> DaEtapa(string etapa) =>
            Secoes.Where(s => s.Etapa == etapa || s.Etapa == Ambas);

        public static string? Pergunta(string id) =>
            Secoes.SelectMany(s => s.Itens).Where(i => i.Id == id).Select(i => i.Pergunta).FirstOrDefault();
    }
}
