using GearTrack.Domain.Common.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens; // Nowoczesny handler
using Microsoft.IdentityModel.Tokens;
using StockSync.Application.Common.Interfaces;
using System.Security.Claims;
using System.Text;

namespace StockSync.Infrastructure.Authentication;

public class JwtProvider(IConfiguration configuration) : IJwtProvider
{
    public string GenerateToken(User user)
    {
        // 1. Przygotowujemy klucz
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 2. Tworzymy deskryptor (opisujemy co ma być w środku)
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim("firstName", user.FirstName),
                new Claim("lastName", user.LastName),
                new Claim("tenantId", user.TenantId.ToString()) 

            ]),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = creds,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"]
        };

        // 3. Używamy nowego, wydajniejszego handlera
        var handler = new JsonWebTokenHandler();

        // Zwraca stringa bezpośrednio
        return handler.CreateToken(tokenDescriptor);
    }
}