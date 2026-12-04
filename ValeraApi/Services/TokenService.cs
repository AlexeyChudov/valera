using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ValeraApi.Models;

namespace ValeraApi.Services;

public sealed class TokenService
{
    public const string AccessTokenType = "access";
    public const string RefreshTokenType = "refresh";
    public static readonly TimeSpan AccessLifetime = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan RefreshLifetime = TimeSpan.FromMinutes(15);

    private readonly IConfiguration _configuration;
    private readonly TokenValidationParameters _validationParameters;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT signing key is not configured.");
        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.Zero
        };
    }

    public string CreateAccessToken(AppUser user) =>
        CreateToken(user, AccessTokenType, AccessLifetime, null);

    public IssuedRefreshToken CreateRefreshToken(AppUser user)
    {
        var expiresAtUtc = DateTime.UtcNow.Add(RefreshLifetime);
        return new IssuedRefreshToken(
            CreateToken(user, RefreshTokenType, RefreshLifetime, Guid.NewGuid().ToString("N")),
            expiresAtUtc);
    }

    public bool TryValidateRefreshToken(string token, out int userId)
    {
        userId = 0;
        try
        {
            var principal = new JwtSecurityTokenHandler()
                .ValidateToken(token, _validationParameters, out _);
            var type = principal.FindFirstValue("token_type");
            var subject = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            return type == RefreshTokenType && int.TryParse(subject, out userId);
        }
        catch (SecurityTokenException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private string CreateToken(AppUser user, string tokenType, TimeSpan lifetime, string? tokenId)
    {
        var key = _configuration["Jwt:Key"]!;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role),
            new("token_type", tokenType)
        };
        if (tokenId is not null)
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, tokenId));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.Add(lifetime),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public sealed record IssuedRefreshToken(string Value, DateTime ExpiresAtUtc);
