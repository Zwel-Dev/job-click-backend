namespace JobClick.Domain.Enums;

/// <summary>Candidate availability — mirrors <c>availability-status.enum.ts</c>.</summary>
public enum AvailabilityStatus
{
    OpenToWork,
    Employed,
    NotLooking,
}

/// <summary>Skill proficiency — mirrors <c>proficiency-level.enum.ts</c>.</summary>
public enum ProficiencyLevel
{
    Beginner,
    Intermediate,
    Advanced,
    Expert,
}

/// <summary>Candidate profile visibility — mirrors <c>profile-visibility.enum.ts</c>.</summary>
public enum ProfileVisibility
{
    Public,
    RecruitersOnly,
    Private,
}

/// <summary>
/// Portfolio link platforms — mirrors <c>portfolio-platform.enum.ts</c>.
/// <c>Linkedin</c>/<c>Github</c> are intentionally single-capitalised so the
/// SCREAMING_SNAKE policy yields <c>LINKEDIN</c>/<c>GITHUB</c> (not LINKED_IN).
/// </summary>
public enum PortfolioPlatform
{
    Linkedin,
    Github,
    Website,
    Behance,
    Dribbble,
}

/// <summary>Coarse experience buckets captured in onboarding — mirrors <c>experience-band.enum.ts</c>.</summary>
public enum ExperienceBand
{
    Entry,
    MidSenior,
    Executive,
}

/// <summary>Why the candidate is job-searching — mirrors <c>job-search-reason.enum.ts</c>.</summary>
public enum JobSearchReason
{
    CareerGrowth,
    RemotePreference,
    CareerSwitch,
    BetterSalary,
}
