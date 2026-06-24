namespace JobClick.Domain.Enums;

/// <summary>
/// Enum members are PascalCase in C#; they serialize to the frontend's
/// SCREAMING_SNAKE_CASE wire values via a global JSON naming policy
/// (e.g. <c>PendingVerification</c> → <c>PENDING_VERIFICATION</c>) and are
/// persisted to MySQL as their PascalCase name. Values mirror
/// <c>src/app/core/enums/*.enum.ts</c> in the Angular frontend.
/// </summary>

/// <summary>Account status — mirrors <c>user-status.enum.ts</c>.</summary>
public enum UserStatus
{
    Active,
    Inactive,
    Suspended,
    PendingVerification,
}

/// <summary>Platform roles — mirrors <c>role-code.enum.ts</c> (ROLES.code).</summary>
public enum RoleCode
{
    PlatformAdmin,
    CompanyAdmin,
    RecruitmentManager,
    Recruiter,
    HiringManager,
    Candidate,
}
