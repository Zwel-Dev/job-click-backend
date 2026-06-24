using JobClick.Domain.Common;

namespace JobClick.Domain.Entities;

/// <summary>Cached candidate→job match breakdown (Project_Doc §9 weighting).</summary>
public class JobMatchScore : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public decimal TotalScore { get; set; }
    public decimal SkillScore { get; set; }
    public decimal ExperienceScore { get; set; }
    public decimal LocationScore { get; set; }
    public decimal SalaryScore { get; set; }
    public decimal EducationScore { get; set; }
    public DateTime CalculatedAt { get; set; }
}

/// <summary>Cached employer→candidate ranking for a job, owned by a recruiter.</summary>
public class CandidateMatchScore : BaseEntity
{
    public long RecruiterId { get; set; }
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public decimal MatchScore { get; set; }
    public DateTime CalculatedAt { get; set; }
}

public class SearchHistory : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string SearchType { get; set; } = null!;
    public string? Keywords { get; set; }
    /// <summary>Stored as native JSON.</summary>
    public string? Filters { get; set; }
    public DateTime SearchedAt { get; set; }
}

public class RecommendationLog : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    /// <summary>best | good | growth | trending | new.</summary>
    public string RecommendationType { get; set; } = null!;
    public decimal Score { get; set; }
    public DateTime GeneratedAt { get; set; }
}
