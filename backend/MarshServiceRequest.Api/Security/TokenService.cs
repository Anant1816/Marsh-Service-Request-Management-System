using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MarshServiceRequest.DAL.Models;
using Microsoft.IdentityModel.Tokens;

namespace MarshServiceRequest.Api.Security;

public interface ITokenService
{
    string CreateToken(User user, IConfiguration configuration);
}

public sealed class JwtTokenService : ITokenService
{
    public string CreateToken(User user, IConfiguration configuration)
    {
        var keyText = configuration["Jwt:Key"] ?? "DEV_ONLY_CHANGE_THIS_SIGNING_KEY_BEFORE_DEPLOYMENT_2026";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.NameIdentifier, user.UserName),
            new(ClaimTypes.Role, user.Role?.RoleName ?? "User")
        };
        var expiry = int.TryParse(configuration["Jwt:ExpiryMinutes"], out var minutes) ? minutes : 480;
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "MarshServiceRequest",
            audience: configuration["Jwt:Audience"] ?? "MarshServiceRequest.React",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
