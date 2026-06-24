using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A messaging thread, scoped to a company.</summary>
public class Conversation : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}

public class ConversationParticipant : BaseEntity
{
    public long ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime? LastReadAt { get; set; }
}

public class Message : BaseEntity
{
    public long ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public long SenderId { get; set; }
    public MessageType MessageType { get; set; } = MessageType.Text;
    public string? Body { get; set; }
    /// <summary>Link to an INTERVIEWS record when this message is an interview invite.</summary>
    public long? InterviewId { get; set; }
    public DateTime SentAt { get; set; }

    public ICollection<MessageAttachment> Attachments { get; set; } = new List<MessageAttachment>();
}

/// <summary>A file attached to a message (frontend supports multiple per message).</summary>
public class MessageAttachment : BaseEntity
{
    public long MessageId { get; set; }
    public Message Message { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string FileUrl { get; set; } = null!;
    public long? SizeBytes { get; set; }
}

public class Notification : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = null!;
    public NotificationType Type { get; set; }
    public string? Content { get; set; }
    /// <summary>Optional in-app deep link (router path).</summary>
    public string? Link { get; set; }
    public string? EntityType { get; set; }
    public long? EntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Per-category channel delivery toggles for a user.</summary>
public class NotificationPreference : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string Category { get; set; } = null!;
    public bool InApp { get; set; } = true;
    public bool Email { get; set; }
    public bool Sms { get; set; }
    public bool Push { get; set; }
}
