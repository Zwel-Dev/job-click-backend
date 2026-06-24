using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A candidate's application to a job. Unique on (job, candidate) — no double-apply.</summary>
public class Application : BaseEntity
{
    public long JobId { get; set; }
    public Job Job { get; set; } = null!;
    public long CandidateId { get; set; }
    public CandidateProfile Candidate { get; set; } = null!;
    public long ResumeId { get; set; }
    public Resume Resume { get; set; } = null!;
    public ApplicationStatus ApplicationStatus { get; set; } = ApplicationStatus.Applied;
    public string? CoverNote { get; set; }
    public decimal? MatchScore { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
    public ICollection<ApplicationScreeningAnswer> ScreeningAnswers { get; set; } = new List<ApplicationScreeningAnswer>();
    public ICollection<ApplicationNote> Notes { get; set; } = new List<ApplicationNote>();
    public ICollection<ApplicationTag> Tags { get; set; } = new List<ApplicationTag>();
    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
    public Offer? Offer { get; set; }
}

public class ApplicationStatusHistory : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public ApplicationStatus Status { get; set; }
    public long? ChangedById { get; set; }
    public string? Remarks { get; set; }
    public DateTime ChangedAt { get; set; }
}

public class ApplicationScreeningAnswer : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public long QuestionId { get; set; }
    public JobScreeningQuestion Question { get; set; } = null!;
    public string Answer { get; set; } = null!;
}

public class ApplicationNote : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public long AuthorId { get; set; }
    public string Body { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class ApplicationTag : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public string Tag { get; set; } = null!;
}

public class Interview : BaseEntity, IAuditableEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public string RoundName { get; set; } = null!;
    public InterviewType InterviewType { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? MeetingLink { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public string? Feedback { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Interviewer> Interviewers { get; set; } = new List<Interviewer>();
}

/// <summary>
/// An interview panelist. <c>UserId</c> is nullable so external panelists can be
/// stored by name/email (the frontend sends interviewer names, not user ids).
/// </summary>
public class Interviewer : BaseEntity
{
    public long InterviewId { get; set; }
    public Interview Interview { get; set; } = null!;
    public long? UserId { get; set; }
    public string Name { get; set; } = null!;
    public string? Email { get; set; }
}

public class Assessment : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public string Name { get; set; } = null!;
    public AssessmentStatus Status { get; set; } = AssessmentStatus.Pending;
    public decimal? Score { get; set; }
    public string? Remarks { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
}

/// <summary>An offer (1:1 with an application).</summary>
public class Offer : BaseEntity
{
    public long ApplicationId { get; set; }
    public Application Application { get; set; } = null!;
    public decimal OfferedSalary { get; set; }
    public string Currency { get; set; } = null!;
    public DateOnly? JoiningDate { get; set; }
    public OfferStatus OfferStatus { get; set; } = OfferStatus.Draft;
    public string? Notes { get; set; }
    public DateTime OfferedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
