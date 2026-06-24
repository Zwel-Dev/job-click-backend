namespace JobClick.Domain.Enums;

/// <summary>Application lifecycle — mirrors <c>application-status.enum.ts</c>.</summary>
public enum ApplicationStatus
{
    Applied,
    Viewed,
    Screening,
    Shortlisted,
    Interview,
    Offer,
    Hired,
    Rejected,
    Withdrawn,
}

/// <summary>Interview format — mirrors <c>interview-type.enum.ts</c>.</summary>
public enum InterviewType
{
    Phone,
    Video,
    Onsite,
    Technical,
    HR,
}

/// <summary>Interview state — mirrors <c>interview-status.enum.ts</c>.</summary>
public enum InterviewStatus
{
    Scheduled,
    Completed,
    Cancelled,
    NoShow,
}

/// <summary>Assessment state — mirrors <c>assessment-status.enum.ts</c>.</summary>
public enum AssessmentStatus
{
    Pending,
    InProgress,
    Submitted,
    Passed,
    Failed,
}

/// <summary>Offer lifecycle — mirrors <c>offer-status.enum.ts</c>.</summary>
public enum OfferStatus
{
    Draft,
    Sent,
    Accepted,
    Rejected,
    Withdrawn,
    Expired,
}
