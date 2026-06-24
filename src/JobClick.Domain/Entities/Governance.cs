using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A surfaced platform-integrity signal (fraud / moderation).</summary>
public class FraudSignal : BaseEntity
{
    public FraudSignalType Type { get; set; }
    public FraudSeverity Severity { get; set; }
    public string? EntityType { get; set; }
    public long? EntityId { get; set; }
    public string? EntityLabel { get; set; }
    public string? Detail { get; set; }
    public bool Resolved { get; set; }
    public DateTime DetectedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

/// <summary>A platform feature toggle.</summary>
public class FeatureFlag : BaseEntity
{
    public string Key { get; set; } = null!;
    public string? Description { get; set; }
    public bool Enabled { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Append-only audit trail of mutating admin actions (before/after JSON snapshots).</summary>
public class AuditLog : BaseEntity
{
    public long? UserId { get; set; }
    public string EntityType { get; set; } = null!;
    public long EntityId { get; set; }
    public long? CompanyId { get; set; }
    public AuditAction Action { get; set; }
    /// <summary>Native JSON.</summary>
    public string? OldValue { get; set; }
    /// <summary>Native JSON.</summary>
    public string? NewValue { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Lightweight user activity feed entry.</summary>
public class ActivityLog : BaseEntity
{
    public long UserId { get; set; }
    public string ActivityType { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
