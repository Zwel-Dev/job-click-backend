namespace JobClick.Domain.Enums;

/// <summary>Platform-integrity signal categories — mirrors <c>fraud-signal-type.enum.ts</c>.</summary>
public enum FraudSignalType
{
    FakeCompany,
    DuplicateJob,
    SpamApplications,
    ScamJob,
    SuspiciousLogin,
}

/// <summary>Severity of a fraud/integrity signal — mirrors <c>fraud-severity.enum.ts</c>.</summary>
public enum FraudSeverity
{
    Low,
    Medium,
    High,
}

/// <summary>Categories of admin mutating action recorded in AUDIT_LOGS — mirrors <c>audit-action.enum.ts</c>.</summary>
public enum AuditAction
{
    Create,
    Update,
    Suspend,
    Reactivate,
    Approve,
    Reject,
    Delete,
}

/// <summary>Channel a verification token is delivered through (email / phone OTP).</summary>
public enum VerificationChannel
{
    Email,
    Phone,
}
