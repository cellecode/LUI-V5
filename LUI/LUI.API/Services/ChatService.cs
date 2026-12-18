using System.Globalization;
using LUI.API.DTOs;
using LUI.API.Excecoes;
using LUI.API.Models;
using LUI.API.Repositories;

namespace LUI.API.Services
{
    public class ChatService : IChatService
    {
        private const int LimiteMensagens = 200;
        private const int TamanhoResumo = 200;

        private readonly IChatRepository _chat;
        private readonly IUsuarioRepository _usuarios;
        private readonly IJornadaRepository _jornadas;
        private readonly Func<DateTime> _agoraUtc;

        public ChatService(IChatRepository chat, IUsuarioRepository usuarios, IJornadaRepository jornadas)
            : this(chat, usuarios, jornadas, () => DateTime.UtcNow) { }

        public ChatService(IChatRepository chat, IUsuarioRepository usuarios, IJornadaRepository jornadas, Func<DateTime> agoraUtc)
        {
            _chat = chat;
            _usuarios = usuarios;
            _jornadas = jornadas;
            _agoraUtc = agoraUtc;
        }

        // =============== trafego ===============

        // Todos os motoristas ativos aparecem, para o trafego poder escrever a qualquer um.
        // Primeiro as conversas com mensagens (mais recente no topo), depois os demais por nome.
        public async Task<List<ConversaDTO>> ListarConversas()
        {
            var motoristas = (await _usuarios.ListarFuncionarios())
                .Where(u => u.Perfil == Perfis.Motorista && u.Ativo).ToList();
            var conversas = (await _chat.ListarConversas()).ToDictionary(c => c.MotoristaId);
            var naoLidas = await _chat.NaoLidasTrafego();
            var emJornada = await MotoristasEmJornada();

            return motoristas
                .Select(u => ParaDto(u, conversas.GetValueOrDefault(u.Id), naoLidas.GetValueOrDefault(u.Id), emJornada.Contains(u.Id)))
                .OrderByDescending(c => c.AtualizadaEm, StringComparer.Ordinal)
                .ThenBy(c => c.Motorista, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public async Task<ConversaDTO> AbrirConversa(AbrirConversaDTO dto)
        {
            var matricula = (dto.Matricula ?? string.Empty).Trim();
            var nome = (dto.Motorista ?? string.Empty).Trim();
            Usuario? motorista = null;
            if (matricula.Length > 0) motorista = await _usuarios.BuscarPorMatricula(matricula);
            if (motorista == null && nome.Length > 0)
            {
                var mesmoNome = (await _usuarios.ListarFuncionarios())
                    .Where(u => u.Perfil == Perfis.Motorista && string.Equals(u.Nome.Trim(), nome, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (mesmoNome.Count > 1)
                    throw new ConflitoException("Há mais de um motorista com esse nome. Informe a matrícula.");
                motorista = mesmoNome.FirstOrDefault();
            }
            if (motorista == null || motorista.Perfil != Perfis.Motorista || !motorista.Ativo)
                throw new NaoEncontradoException("Motorista não encontrado.");

            var conversa = await _chat.BuscarConversa(motorista.Id);
            var naoLidas = (await _chat.NaoLidasTrafego()).GetValueOrDefault(motorista.Id);
            var online = (await MotoristasEmJornada()).Contains(motorista.Id);
            return ParaDto(motorista, conversa, naoLidas, online);
        }

        public async Task<List<MensagemDTO>> MensagensDaConversa(string conversaId)
        {
            var motorista = await MotoristaDaConversa(conversaId);
            return (await _chat.Mensagens(motorista.Id, LimiteMensagens)).Select(m => ParaDto(m)).ToList();
        }

        public async Task<MensagemDTO> EnviarDoTrafego(string conversaId, int agenteId, string texto)
        {
            var motorista = await MotoristaDaConversa(conversaId);
            return await Gravar(motorista.Id, AutorChat.Trafego, agenteId, texto);
        }

        public async Task MarcarLidaTrafego(string conversaId)
        {
            var motorista = await MotoristaDaConversa(conversaId);
            var conversa = await _chat.BuscarConversa(motorista.Id);
            if (conversa == null) return;   // sem mensagens, nada a marcar
            conversa.LidaTrafegoEm = _agoraUtc();
            await _chat.Salvar();
        }

        // =============== motorista ===============

        public async Task<List<MensagemDTO>> MinhasMensagens(int motoristaId) =>
            (await _chat.Mensagens(motoristaId, LimiteMensagens)).Select(m => ParaDto(m)).ToList();

        public async Task<MensagemDTO> EnviarDoMotorista(int motoristaId, string texto) =>
            await Gravar(motoristaId, AutorChat.Motorista, motoristaId, texto);

        // =============== apoio ===============

        private async Task<MensagemDTO> Gravar(int motoristaId, string autor, int autorId, string texto)
        {
            var limpo = (texto ?? string.Empty).Trim();
            if (limpo.Length == 0) throw new RegraNegocioException("Escreva a mensagem.");
            if (limpo.Length > 1000) throw new RegraNegocioException("A mensagem deve ter no máximo 1000 caracteres");

            var agora = _agoraUtc();
            var conversa = await _chat.BuscarConversa(motoristaId);
            var nova = conversa == null;
            conversa ??= new ConversaChat { MotoristaId = motoristaId };
            conversa.AtualizadaEm = agora;
            conversa.UltimaMensagem = limpo.Length > TamanhoResumo ? limpo[..(TamanhoResumo - 1)] + "…" : limpo;
            // Quem do trafego responde ja leu o que o motorista mandou antes.
            if (autor == AutorChat.Trafego) conversa.LidaTrafegoEm = agora;

            var mensagem = new MensagemChat
            {
                MotoristaId = motoristaId,
                Autor = autor,
                AutorId = autorId,
                Texto = limpo,
                EnviadaEm = agora
            };
            await _chat.AdicionarMensagem(conversa, nova, mensagem);
            return ParaDto(mensagem);
        }

        private async Task<Usuario> MotoristaDaConversa(string conversaId)
        {
            if (!int.TryParse(conversaId, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
                throw new NaoEncontradoException("Conversa não encontrada.");
            var motorista = await _usuarios.BuscarPorId(id);
            if (motorista == null || motorista.Perfil != Perfis.Motorista)
                throw new NaoEncontradoException("Conversa não encontrada.");
            return motorista;
        }

        private async Task<HashSet<int>> MotoristasEmJornada() =>
            (await _jornadas.ListarOperacoes(_agoraUtc().AddYears(1)))
                .Where(o => o.Status != StatusOperacao.Concluido)
                .Select(o => o.UsuarioId).ToHashSet();

        private static ConversaDTO ParaDto(Usuario u, ConversaChat? c, int naoLidas, bool online) => new()
        {
            Id = u.Id.ToString(CultureInfo.InvariantCulture),
            Motorista = u.Nome,
            Matricula = u.Matricula,
            Online = online,
            Alerta = false,
            NaoLidas = naoLidas,
            UltimaMensagem = c?.UltimaMensagem ?? string.Empty,
            AtualizadaEm = c == null ? string.Empty : DateTime.SpecifyKind(c.AtualizadaEm, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture)
        };

        private static MensagemDTO ParaDto(MensagemChat m) => new()
        {
            Id = m.Id.ToString(CultureInfo.InvariantCulture),
            ConversaId = m.MotoristaId.ToString(CultureInfo.InvariantCulture),
            Autor = m.Autor == AutorChat.Motorista ? "motorista" : "eu",
            Texto = m.Texto,
            EnviadaEm = DateTime.SpecifyKind(m.EnviadaEm, DateTimeKind.Utc)
        };
    }
}
