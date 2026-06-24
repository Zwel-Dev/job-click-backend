using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>An employer organization. Soft-deletable.</summary>
public class Company : BaseEntity, IAuditableEntity, ISoftDeletable
{
    public string CompanyCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? LogoUrl { get; set; }
    public string? Website { get; set; }
    public string? Industry { get; set; }
    public CompanySize? CompanySize { get; set; }
    public string? Description { get; set; }
    public CompanyStatus Status { get; set; } = CompanyStatus.Active;
    public bool Verified { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<CompanyLocation> Locations { get; set; } = new List<CompanyLocation>();
    public ICollection<Department> Departments { get; set; } = new List<Department>();
    public ICollection<CompanyVerification> Verifications { get; set; } = new List<CompanyVerification>();
    public ICollection<CompanyInvitation> Invitations { get; set; } = new List<CompanyInvitation>();
}

/// <summary>An office/site for a company.</summary>
public class CompanyLocation : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string? State { get; set; }
    public string City { get; set; } = null!;
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public bool IsHeadOffice { get; set; }
}

/// <summary>An org unit that owns jobs.</summary>
public class Department : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}

/// <summary>A company verification submission and its review outcome.</summary>
public class CompanyVerification : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string? RegistrationNo { get; set; }
    public string? TaxNo { get; set; }
    public string? OfficialEmail { get; set; }
    public string? Website { get; set; }
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public string? RejectionReason { get; set; }
    public long? VerifiedById { get; set; }
    public User? VerifiedBy { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public ICollection<VerificationDocument> Documents { get; set; } = new List<VerificationDocument>();
}

/// <summary>A file attached to a verification submission.</summary>
public class VerificationDocument : BaseEntity
{
    public long VerificationId { get; set; }
    public CompanyVerification Verification { get; set; } = null!;
    public string Label { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string FileUrl { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
}

/// <summary>An invitation for someone to join a company in a given role.</summary>
public class CompanyInvitation : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Email { get; set; } = null!;
    public long RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string Token { get; set; } = null!;
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public long InvitedById { get; set; }
    public long? AcceptedUserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
