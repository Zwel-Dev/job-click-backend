using JobClick.Domain.Common;

namespace JobClick.Domain.Entities;

/// <summary>A recruiter-curated collection of candidates within a company.</summary>
public class TalentPool : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<TalentPoolCandidate> Candidates { get; set; } = new List<TalentPoolCandidate>();
}

public class TalentPoolCandidate : BaseEntity
{
    public long TalentPoolId { get; set; }
    public TalentPool TalentPool { get; set; } = null!;
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long? AddedById { get; set; }
    public DateTime AddedAt { get; set; }
}

/// <summary>A candidate bookmarking a job. Unique on (candidate, job).</summary>
public class SavedJob : BaseEntity
{
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public DateTime SavedAt { get; set; }
}
