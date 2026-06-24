namespace JobClick.Domain.Common;

/// <summary>Base for every persistent entity — a <c>bigint AUTO_INCREMENT</c> surrogate key (C# <c>long</c>).</summary>
public abstract class BaseEntity
{
    public long Id { get; set; }
}

/// <summary>Carries created/updated timestamps; stamped automatically on SaveChanges (UTC).</summary>
public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
}

/// <summary>Soft-deletable: a non-null <c>DeletedAt</c> hides the row via a global query filter.</summary>
public interface ISoftDeletable
{
    DateTime? DeletedAt { get; set; }
}
