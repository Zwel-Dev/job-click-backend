namespace JobClick.Domain.Enums;

/// <summary>In-app notification categories — mirrors <c>notification-type.enum.ts</c>.</summary>
public enum NotificationType
{
    NewApplication,
    ApplicationUpdate,
    NewMessage,
    InterviewInvite,
    OfferResponse,
    JobRecommendation,
    VerificationUpdate,
    System,
}

/// <summary>Notification delivery channels — mirrors <c>notification-channel.enum.ts</c>.</summary>
public enum NotificationChannel
{
    InApp,
    Email,
    Sms,
    Push,
}

/// <summary>Message kind — backend-side enum for MESSAGES.message_type (invite cards / system messages).</summary>
public enum MessageType
{
    Text,
    InterviewInvite,
    System,
}

/// <summary>Subscription lifecycle — mirrors <c>subscription-status.enum.ts</c>.</summary>
public enum SubscriptionStatus
{
    Active,
    Trialing,
    PastDue,
    Expired,
    Cancelled,
}

/// <summary>Payment lifecycle — mirrors <c>payment-status.enum.ts</c>.</summary>
public enum PaymentStatus
{
    Paid,
    Pending,
    Failed,
    Refunded,
}

/// <summary>Billing cadence for a subscription plan.</summary>
public enum BillingCycle
{
    Monthly,
    Yearly,
}

/// <summary>Invoice lifecycle (ERD INVOICES.status).</summary>
public enum InvoiceStatus
{
    Draft,
    Issued,
    Paid,
    Void,
}

/// <summary>Stored payment-method kind (ERD PAYMENT_METHODS.type).</summary>
public enum PaymentMethodType
{
    Card,
    Bank,
}
