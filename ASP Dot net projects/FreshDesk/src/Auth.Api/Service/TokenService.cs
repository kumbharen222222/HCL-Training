using System.Security.Claims;
using Auth.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Api.Services;

public class TokenService(IConfiguration config)
{
    public string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("name", user.Name),
            new("email", user.Email),
            new("role", user.Role)
        };

        if (user.ContactId is not null)
        {
            claims.Add(new("contact_id", user.ContactId.Value.ToString()));
        }

        return Create(claims, TimeSpan.FromHours(1));
    }

    public string CreateServiceToken()
    {
        var claims = new List<Claim>
        {
            new("sub", "auth-api"),
            new("name", "Auth.API"),
            new("role", "Service")
        };

        return Create(claims, TimeSpan.FromMinutes(1));
    }

    private string Create(List<Claim> claims, TimeSpan lifetime)
    {
        var jwt = config.GetSection("Jwt");
        var encodedKey = jwt["Key"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:Key' is required.");
        var issuer = jwt["Issuer"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:Issuer' is required.");
        var audience = jwt["Audience"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:Audience' is required.");

        var keyBytes = Convert.FromBase64String(encodedKey);
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("The JWT signing key must be at least 32 bytes.");
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(lifetime),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(keyBytes),
                SecurityAlgorithms.HmacSha256),
            Issuer = issuer,
            Audience = audience
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}