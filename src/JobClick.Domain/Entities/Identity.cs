using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A platform account. Soft-deletable (closed accounts keep their history).</summary>
public class User : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public Guid Uuid { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public UserStatus Status { get; set; } = UserStatus.PendingVerification;
    public bool EmailVerified { get; set; }
    public bool PhoneVerified { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public CandidateProfile? CandidateProfile { get; set; }
}

/// <summary>A platform role (seeded reference data).</summary>
public class Role : BaseEntity
{
    public RoleCode Code { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

/// <summary>
/// Assignment of a role to a user, optionally scoped to a company.
/// <c>CompanyId</c> is null for Candidate and PlatformAdmin (not company-scoped).
/// </summary>
public class UserRole : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public long? CompanyId { get; set; }
    public Company? Company { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>A persisted (hashed) refresh token for rotation-based session renewal.</summary>
public class RefreshToken : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsActive => RevokedAt is null && ExpiresAt > DateTime.UtcNow;
}

/// <summary>Email/phone OTP or verification link token (hashed).</summary>
public class VerificationToken : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public VerificationChannel Channel { get; set; }
    public string CodeHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? ConsumedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>A single-use password-reset token (hashed).</summary>
public class PasswordResetToken : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
