using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PitStop.API.Services
{
    public class JwtService
    {
        public string GenerarToken(
            string correo,
            string rol)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, correo),
                new Claim(ClaimTypes.Role, rol)
            };

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                    "PitStop2026SuperClaveJWT123456789"));

            var cred =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token =
                new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: cred);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
        
    }
}