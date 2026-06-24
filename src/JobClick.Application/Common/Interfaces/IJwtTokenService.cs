using JobClick.Domain.Entities;
using JobClick.Domain.Enums;

namespace JobClick.Application.Common.Interfaces;

/// <summary>An issued access token and its absolute UTC expiry.</summary>
public readonly record struct AccessToken(string Token, DateTime ExpiresAt);

/// <summary>Issues JWT access tokens and opaque refresh tokens.</summary>
public interface IJwtTokenService
{
    AccessToken CreateAccessToken(User user, IReadOnlyCollection<RoleCode> roles, long? companyId);

    /// <summary>A cryptographically-random opaque refresh token (returned to the client).</summary>
    string CreateRefreshToken();

    /// <summary>Deterministic hash of an opaque token for at-rest storage/lookup.</summary>
    string HashToken(string token);
}
