using Application.Abstractions;
using Application.Auth;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace CinemaAPI.Auth
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration _config;

        public JwtTokenGenerator(IConfiguration config)
        {
            _config = config;
        }

        public TokenDto NapraviToken(KorisnikInfo korisnik)
        {
            var jwt = _config.GetSection("Jwt");
            var istice = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("TrajanjeMinuta"));

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, korisnik.Id),   // id korisnika, kasnije KupacId
            new(JwtRegisteredClaimNames.Email, korisnik.Email)
        };
            claims.AddRange(korisnik.Uloge.Select(u => new Claim("role", u)));

            var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

            var opis = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = istice,
                Issuer = jwt["Issuer"],
                Audience = jwt["Audience"],
                SigningCredentials = new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(opis);
            return new TokenDto(token, istice, korisnik.Email, korisnik.Uloge);
        }
    }
}
