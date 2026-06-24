using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A job posting. Soft-deletable; carries the approval workflow + moderation flags.</summary>
public class Job : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public long? DepartmentId { get; set; }
    public Department? Department { get; set; }
    /// <summary>Owning recruiter (USERS).</summary>
    public long RecruiterId { get; set; }

    public string Title { get; set; } = null!;
    public EmploymentType EmploymentType { get; set; }
    public WorkMode WorkMode { get; set; }
    public SeniorityLevel SeniorityLevel { get; set; }
    public string? Description { get; set; }
    public string? Requirements { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string? Currency { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Draft;
    public JobApprovalStage ApprovalStage { get; set; } = JobApprovalStage.PendingManager;
    public bool Flagged { get; set; }
    public string? FlagReason { get; set; }
    public long? DuplicateOfId { get; set; }
    public int ViewCount { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiredAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<JobSkill> Skills { get; set; } = new List<JobSkill>();
    public ICollection<JobBenefit> Benefits { get; set; } = new List<JobBenefit>();
    public ICollection<JobLocation> Locations { get; set; } = new List<JobLocation>();
    public ICollection<JobScreeningQuestion> ScreeningQuestions { get; set; } = new List<JobScreeningQuestion>();
    public ICollection<JobApprovalHistory> ApprovalHistory { get; set; } = new List<JobApprovalHistory>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}

public class JobSkill : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public bool Required { get; set; }
    public int Weight { get; set; }
}

public class JobBenefit : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public string BenefitName { get; set; } = null!;
    public string? Description { get; set; }
}

public class JobLocation : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string? State { get; set; }
    public string City { get; set; } = null!;
    public string? Address { get; set; }
}

public class JobScreeningQuestion : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public ScreeningQuestionType Type { get; set; }
    public string Prompt { get; set; } = null!;
    public bool Required { get; set; }
    /// <summary>Stored as a JSON string array (options for SingleChoice).</summary>
    public List<string>? Options { get; set; }
    public int SortOrder { get; set; }
}

public class JobApprovalHistory : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public JobApprovalStage Stage { get; set; }
    /// <summary>Submit | Approve | Reject.</summary>
    public string Action { get; set; } = null!;
    public long ActorId { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>A job view event (behavioral signal); <c>UserId</c> null for anonymous.</summary>
public class JobView : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public long? UserId { get; set; }
    public DateTime ViewedAt { get; set; }
}
