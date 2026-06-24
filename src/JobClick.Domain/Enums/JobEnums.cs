namespace JobClick.Domain.Enums;

/// <summary>Employment type — mirrors <c>employment-type.enum.ts</c>.</summary>
public enum EmploymentType
{
    FullTime,
    PartTime,
    Contract,
    Internship,
    Temporary,
}

/// <summary>Work arrangement — mirrors <c>work-mode.enum.ts</c>.</summary>
public enum WorkMode
{
    Onsite,
    Remote,
    Hybrid,
}

/// <summary>Seniority level — mirrors <c>seniority-level.enum.ts</c>.</summary>
public enum SeniorityLevel
{
    Entry,
    Junior,
    Mid,
    Senior,
    Lead,
    Manager,
    Executive,
}

/// <summary>Job posting lifecycle — mirrors <c>job-status.enum.ts</c>.</summary>
public enum JobStatus
{
    Draft,
    PendingApproval,
    Published,
    Paused,
    Closed,
    Archived,
    Expired,
}

/// <summary>Job approval workflow stage — mirrors <c>job-approval-stage.enum.ts</c>.</summary>
public enum JobApprovalStage
{
    PendingManager,
    PendingAdmin,
    Approved,
    Rejected,
}

/// <summary>Type of a job's custom screening question — mirrors <c>screening-question-type.enum.ts</c>.</summary>
public enum ScreeningQuestionType
{
    Text,
    YesNo,
    SingleChoice,
    Numeric,
}
