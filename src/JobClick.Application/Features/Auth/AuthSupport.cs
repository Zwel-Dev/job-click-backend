using System.Security.Cryptography;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Entities;
using JobClick.Domain.Enums;
using JobClick.Domain.Models;

namespace JobClick.Application.Features.Auth;

/// <summary>
/// Shared helpers for the Auth feature: projecting a <see cref="User"/> to a
/// <see cref="UserDto"/> and issuing a persisted session (access + rotated
/// refresh token). Expects the user to be loaded with its
/// <c>UserRoles → Role</c> (and optionally <c>Company</c>).
/// </summary>
internal static class AuthSupport
{
    public static IReadOnlyList<RoleCode> ResolveRoles(User user) =>
        user.UserRoles.Select(r => r.Role.Code).Distinct().ToArray();

    public static UserRole? CompanyMembership(User user) =>
        user.UserRoles.FirstOrDefault(r => r.CompanyId != null);

    public static UserDto ToUserDto(User user)
    {
        var membership = CompanyMembership(user);
        var company = membership?.Company;
        return new UserDto
        {
            Id = user.Id,
            Uuid = user.Uuid.ToString(),
            Email = user.Email,
            Phone = user.Phone,
            FullName = user.FullName,
            AvatarUrl = user.ProfilePhotoUrl,
            Status = user.Status,
            EmailVerified = user.EmailVerified,
            PhoneVerified = user.PhoneVerified,
            Roles = ResolveRoles(user),
            CompanyId = membership?.CompanyId,
            CompanyName = company?.Name,
            CompanyDomain = ExtractDomain(company?.Website),
            CompanyLogoUrl = company?.LogoUrl,
            LastLoginAt = user.LastLoginAt,
        };
    }

    /// <summary>Issues an access token and persists a new (hashed) refresh token; returns the session.</summary>
    public static async Task<AuthSessionDto> IssueSessionAsync(
        IAppDbContext db,
        IJwtTokenService jwt,
        JwtAuth options,
        User user,
        string? userAgent,
        string? ip,
        CancellationToken ct)
    {
        var roles = ResolveRoles(user);
        var companyId = CompanyMembership(user)?.CompanyId;

        var access = jwt.CreateAccessToken(user, roles, companyId);
        var refresh = jwt.CreateRefreshToken();

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = jwt.HashToken(refresh),
            UserAgent = userAgent,
            IpAddress = ip,
            ExpiresAt = DateTime.UtcNow.AddMinutes(options.RefreshTokenExpiryMinutes),
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);

        return new AuthSessionDto
        {
            Token = access.Token,
            RefreshToken = refresh,
            ExpiresAt = access.ExpiresAt,
            User = ToUserDto(user),
        };
    }

    /// <summary>A 6-digit numeric OTP.</summary>
    public static string GenerateOtp() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    /// <summary>A URL-safe random token (for password reset / verification links).</summary>
    public static string GenerateUrlToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static string? ExtractDomain(string? website)
    {
        if (string.IsNullOrWhiteSpace(website)) return null;
        var w = website.Trim();
        if (!w.Contains("://")) w = "https://" + w;
        return Uri.TryCreate(w, UriKind.Absolute, out var uri) ? uri.Host.Replace("www.", "") : null;
    }
}
