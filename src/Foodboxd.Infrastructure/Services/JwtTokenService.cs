using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Foodboxd.Infrastructure.Services;

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public AuthTokenDto GenerateToken(Guid userId, string email, string username)
    {
        var jwtSection = configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var expires = DateTimeOffset.UtcNow.AddHours(int.Parse(jwtSection["ExpiresHours"] ?? "24"));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new("username", username)
        };

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expires.UtcDateTime,
            signingCredentials: credentials);

        return new AuthTokenDto(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
