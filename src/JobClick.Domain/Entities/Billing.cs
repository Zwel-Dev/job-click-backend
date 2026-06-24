using JobClick.Domain.Common;
using JobClick.Domain.Enums;

namespace JobClick.Domain.Entities;

/// <summary>A subscription plan (seeded reference data: free / business / enterprise).</summary>
public class SubscriptionPlan : BaseEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;
    public int MaxJobs { get; set; }
    public int MaxRecruiters { get; set; }
    public bool CandidateSearch { get; set; }
    public bool Active { get; set; } = true;

    public ICollection<SubscriptionPlanFeature> Features { get; set; } = new List<SubscriptionPlanFeature>();
}

public class SubscriptionPlanFeature : BaseEntity
{
    public long PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;
    public string Feature { get; set; } = null!;
}

public class Subscription : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public long PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool AutoRenew { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Trialing;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

public class PaymentMethod : BaseEntity
{
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public PaymentMethodType Type { get; set; }
    public string? Brand { get; set; }
    public string? Last4 { get; set; }
    public int? ExpMonth { get; set; }
    public int? ExpYear { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Payment : BaseEntity
{
    public long SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } = null!;
    public long? PaymentMethodId { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;
    /// <summary>Display label for the method, e.g. "Visa •••• 4242".</summary>
    public string? PaymentMethodLabel { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DateTime? PaidAt { get; set; }
}

public class Invoice : BaseEntity
{
    public long SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } = null!;
    public long? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    public string InvoiceNo { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    public DateOnly? IssuedAt { get; set; }
    public DateOnly? DueAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
