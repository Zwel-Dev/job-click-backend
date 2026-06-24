using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A candidate's profile (1:1 with a User).</summary>
public class CandidateProfile : BaseEntity, IAuditableEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? CareerObjective { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? Address { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public string? SalaryCurrency { get; set; }
    public WorkMode? WorkMode { get; set; }
    public ProfileVisibility ProfileVisibility { get; set; } = ProfileVisibility.RecruitersOnly;
    public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.OpenToWork;
    public decimal ProfileCompletion { get; set; }
    /// <summary>Denormalized counter of recruiter profile views (see <see cref="CandidateProfileView"/>).</summary>
    public int ProfileViews { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<CandidatePreferredTitle> PreferredTitles { get; set; } = new List<CandidatePreferredTitle>();
    public ICollection<CandidatePreferredLocation> PreferredLocations { get; set; } = new List<CandidatePreferredLocation>();
    public ICollection<CandidatePreferredEmploymentType> PreferredEmploymentTypes { get; set; } = new List<CandidatePreferredEmploymentType>();
    public ICollection<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
    public ICollection<CandidateExperience> Experiences { get; set; } = new List<CandidateExperience>();
    public ICollection<CandidateEducation> Educations { get; set; } = new List<CandidateEducation>();
    public ICollection<CandidateCertification> Certifications { get; set; } = new List<CandidateCertification>();
    public ICollection<CandidatePortfolio> Portfolios { get; set; } = new List<CandidatePortfolio>();
    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
}

public class CandidatePreferredTitle : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string Title { get; set; } = null!;
}

public class CandidatePreferredLocation : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string Location { get; set; } = null!;
}

public class CandidatePreferredEmploymentType : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public EmploymentType EmploymentType { get; set; }
}

/// <summary>A skill in the canonical taxonomy.</summary>
public class Skill : BaseEntity
{
    public string SkillCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Category { get; set; }

    public ICollection<SkillAlias> Aliases { get; set; } = new List<SkillAlias>();
}

public class SkillAlias : BaseEntity
{
    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public string AliasName { get; set; } = null!;
}

public class CandidateSkill : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public ProficiencyLevel ProficiencyLevel { get; set; }
    public int YearsExperience { get; set; }
}

public class CandidateExperience : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string JobTitle { get; set; } = null!;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool CurrentJob { get; set; }
    public string? Responsibilities { get; set; }
    public string? Achievements { get; set; }
}

public class CandidateEducation : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string Institution { get; set; } = null!;
    public string Degree { get; set; } = null!;
    public string? Major { get; set; }
    public decimal? Gpa { get; set; }
    public int? GraduationYear { get; set; }
}

public class CandidateCertification : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string CertificationName { get; set; } = null!;
    public string? Issuer { get; set; }
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}

public class CandidatePortfolio : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public PortfolioPlatform Platform { get; set; }
    public string Url { get; set; } = null!;
}

/// <summary>An uploaded resume file; one may be the candidate's default.</summary>
public class Resume : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string FileUrl { get; set; } = null!;
    public long SizeBytes { get; set; }
    public string? MimeType { get; set; }
    public bool IsDefault { get; set; }
    public DateTime UploadedAt { get; set; }
}

/// <summary>Candidate onboarding survey answers (1:1 with a User) feeding the recommendation engine.</summary>
public class OnboardingSurvey : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string RoleAppliedFor { get; set; } = null!;
    public JobSearchReason ReasonForJobSearch { get; set; }
    public EmploymentType JobTypePreference { get; set; }
    public WorkMode WorkModePreference { get; set; }
    public ExperienceBand ExperienceLevel { get; set; }
    /// <summary>Stored as a JSON string array.</summary>
    public List<string> SkillsKeywords { get; set; } = new();
    public DateTime? CompletedAt { get; set; }
}

/// <summary>A recruiter viewing a candidate profile (behavioral signal; mirrors JOB_VIEWS for candidates).</summary>
public class CandidateProfileView : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long? ViewerUserId { get; set; }
    public DateTime ViewedAt { get; set; }
}
