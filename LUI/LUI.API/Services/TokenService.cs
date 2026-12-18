using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LUI.API.DTOs;
using LUI.API.Mapeamentos;
using LUI.API.Models;
using LUI.API.Seguranca;
using Microsoft.IdentityModel.Tokens;

namespace LUI.API.Services
{
    public class TokenService : ITokenService
    {
        private const int HorasDeSessao = 8;   // igual ao front (sessao de 8 h)

        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SessaoDTO CriarSessao(Usuario usuario)
        {
            var expiraEm = DateTime.UtcNow.AddHours(HorasDeSessao);

            return new SessaoDTO
            {
                Token = GerarToken(usuario, expiraEm),
                ExpiraEm = expiraEm,
                Usuario = usuario.ParaSessaoDto()
            };
        }

        private string GerarToken(Usuario usuario, DateTime expiraEm)
        {
            // MESMA chave, emissor e publico configurados em AutenticacaoExtensions,
            // senao o token gerado aqui seria recusado na validacao.
            var chave = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);

            var claims = new List<Claim>
            {
                new(NomesDeClaims.Id, usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new(NomesDeClaims.Nome, usuario.Nome),
                new(NomesDeClaims.Matricula, usuario.Matricula),
                new(NomesDeClaims.Perfil, usuario.Perfil),                 // base das politicas por perfil
                new(NomesDeClaims.VersaoToken, usuario.VersaoToken.ToString(CultureInfo.InvariantCulture)),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // So existe enquanto a senha provisoria nao foi trocada
            if (usuario.PrimeiroAcesso)
                claims.Add(new Claim(NomesDeClaims.PrimeiroAcesso, "true"));

            var descritor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiraEm,
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(chave), SecurityAlgorithms.HmacSha256Signature)
            };

            var manipulador = new JwtSecurityTokenHandler();
            return manipulador.WriteToken(manipulador.CreateToken(descritor));
        }
    }
}
