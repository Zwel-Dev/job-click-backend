using JobClick.Domain.Enums;

namespace JobClick.Application.Features.Auth;

/// <summary>Authenticated user shape consumed by the Angular frontend (user.model.ts).</summary>
public class UserDto
{
    public long Id { get; init; }
    public string Uuid { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? Phone { get; init; }
    public string FullName { get; init; } = null!;
    public string? AvatarUrl { get; init; }
    public UserStatus Status { get; init; }
    public bool EmailVerified { get; init; }
    public bool PhoneVerified { get; init; }
    public IReadOnlyList<RoleCode> Roles { get; init; } = Array.Empty<RoleCode>();
    public long? CompanyId { get; init; }
    public string? CompanyName { get; init; }
    public string? CompanyDomain { get; init; }
    public string? CompanyLogoUrl { get; init; }
    public DateTime? LastLoginAt { get; init; }
}

/// <summary>Successful authentication result (auth.model.ts → AuthSession).</summary>
public class AuthSessionDto
{
    public string Token { get; init; } = null!;
    public string RefreshToken { get; init; } = null!;
    public DateTime ExpiresAt { get; init; }
    public UserDto User { get; init; } = null!;
}

/// <summary>Result of a registration call (auth.model.ts → RegisterResult).</summary>
public class RegisterResultDto
{
    public long UserId { get; init; }
    public string Email { get; init; } = null!;
    public bool RequiresVerification { get; init; }
}
