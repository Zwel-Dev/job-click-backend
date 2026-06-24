using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Entities;
using JobClick.Domain.Enums;
using JobClick.Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace JobClick.Infrastructure.Services;

/// <summary>
/// Issues HS256 JWT access tokens and opaque refresh tokens. The access token
/// carries the <c>userID</c> claim that <see cref="CurrentUserContext"/> reads.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly JwtAuth _options;

    public JwtTokenService(IOptions<JwtAuth> options) => _options = options.Value;

    public AccessToken CreateAccessToken(User user, IReadOnlyCollection<RoleCode> roles, long? companyId)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(_options.TokenLifeTime <= 0 ? 60 : _options.TokenLifeTime);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("userID", user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("fullName", user.FullName),
        };
        if (companyId is not null) claims.Add(new Claim("companyID", companyId.Value.ToString()));
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r.ToString())));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Issuer,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: creds);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public string CreateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
