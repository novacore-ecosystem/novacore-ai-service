using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.IdentityModel.Tokens;

namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Signs tokens with the development key, as the identity service would
/// </summary>
public static class TestTokens
{
    public static string Create(params string[] permissions)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
        };
        claims.AddRange(permissions.Select(x => new Claim("permission", x)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("local-development-only-signing-key-change-me"));
        var token = new JwtSecurityToken(
            "novacore",
            "novacore",
            claims,
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
