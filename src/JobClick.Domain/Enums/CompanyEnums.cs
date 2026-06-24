namespace JobClick.Domain.Enums;

/// <summary>Company account state — mirrors <c>company-status.enum.ts</c>.</summary>
public enum CompanyStatus
{
    Active,
    Suspended,
    Closed,
}

/// <summary>Company headcount band — mirrors <c>company-size.enum.ts</c>.</summary>
public enum CompanySize
{
    Solo,
    Small,
    Medium,
    Large,
    Enterprise,
}

/// <summary>Company verification state — mirrors <c>verification-status.enum.ts</c>.</summary>
public enum VerificationStatus
{
    Unverified,
    Pending,
    Verified,
    Rejected,
}

/// <summary>Company invitation lifecycle — mirrors <c>invitation-status.enum.ts</c>.</summary>
public enum InvitationStatus
{
    Pending,
    Accepted,
    Revoked,
    Expired,
}

/// <summary>Team member state within a company — mirrors <c>member-status.enum.ts</c>.</summary>
public enum MemberStatus
{
    Active,
    Invited,
    Deactivated,
}
