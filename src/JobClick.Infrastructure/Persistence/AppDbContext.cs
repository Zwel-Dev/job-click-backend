using System.Text.Json;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Common;
using JobClick.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
// 'Application' the entity collides with the 'JobClick.Application' namespace — alias it.
using ApplicationEntity = JobClick.Domain.Entities.Application;

namespace JobClick.Infrastructure.Persistence;

/// <summary>
/// Job Click application database context (MySQL via Pomelo). Maps every ERD
/// aggregate. Cross-cutting model rules are applied in <see cref="OnModelCreating"/>:
/// enums persist as strings, decimals as <c>DECIMAL(18,2)</c>, multi-value JSON
/// columns, unique business keys, and soft-delete query filters. Column names are
/// snake_cased by the EFCore.NamingConventions plugin configured in DI.
/// </summary>
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Identity & auth
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<VerificationToken> VerificationTokens => Set<VerificationToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    // Company
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyLocation> CompanyLocations => Set<CompanyLocation>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<CompanyVerification> CompanyVerifications => Set<CompanyVerification>();
    public DbSet<VerificationDocument> VerificationDocuments => Set<VerificationDocument>();
    public DbSet<CompanyInvitation> CompanyInvitations => Set<CompanyInvitation>();

    // Candidate
    public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
    public DbSet<CandidatePreferredTitle> CandidatePreferredTitles => Set<CandidatePreferredTitle>();
    public DbSet<CandidatePreferredLocation> CandidatePreferredLocations => Set<CandidatePreferredLocation>();
    public DbSet<CandidatePreferredEmploymentType> CandidatePreferredEmploymentTypes => Set<CandidatePreferredEmploymentType>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<SkillAlias> SkillAliases => Set<SkillAlias>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<CandidateExperience> CandidateExperiences => Set<CandidateExperience>();
    public DbSet<CandidateEducation> CandidateEducations => Set<CandidateEducation>();
    public DbSet<CandidateCertification> CandidateCertifications => Set<CandidateCertification>();
    public DbSet<CandidatePortfolio> CandidatePortfolios => Set<CandidatePortfolio>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<OnboardingSurvey> OnboardingSurveys => Set<OnboardingSurvey>();
    public DbSet<CandidateProfileView> CandidateProfileViews => Set<CandidateProfileView>();

    // Jobs
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobSkill> JobSkills => Set<JobSkill>();
    public DbSet<JobBenefit> JobBenefits => Set<JobBenefit>();
    public DbSet<JobLocation> JobLocations => Set<JobLocation>();
    public DbSet<JobScreeningQuestion> JobScreeningQuestions => Set<JobScreeningQuestion>();
    public DbSet<JobApprovalHistory> JobApprovalHistories => Set<JobApprovalHistory>();
    public DbSet<JobView> JobViews => Set<JobView>();

    // Applications
    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
    public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
    public DbSet<ApplicationScreeningAnswer> ApplicationScreeningAnswers => Set<ApplicationScreeningAnswer>();
    public DbSet<ApplicationNote> ApplicationNotes => Set<ApplicationNote>();
    public DbSet<ApplicationTag> ApplicationTags => Set<ApplicationTag>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Interviewer> Interviewers => Set<Interviewer>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<Offer> Offers => Set<Offer>();

    // Sourcing
    public DbSet<TalentPool> TalentPools => Set<TalentPool>();
    public DbSet<TalentPoolCandidate> TalentPoolCandidates => Set<TalentPoolCandidate>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();

    // Recommendation
    public DbSet<JobMatchScore> JobMatchScores => Set<JobMatchScore>();
    public DbSet<CandidateMatchScore> CandidateMatchScores => Set<CandidateMatchScore>();
    public DbSet<SearchHistory> SearchHistories => Set<SearchHistory>();
    public DbSet<RecommendationLog> RecommendationLogs => Set<RecommendationLog>();

    // Communication
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationParticipant> ConversationParticipants => Set<ConversationParticipant>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<MessageAttachment> MessageAttachments => Set<MessageAttachment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();

    // Billing
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<SubscriptionPlanFeature> SubscriptionPlanFeatures => Set<SubscriptionPlanFeature>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    // Governance
    public DbSet<FraudSignal> FraudSignals => Set<FraudSignal>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        ConfigureKeysAndRelationships(modelBuilder);
        ConfigureJsonColumns(modelBuilder);
        ApplyGlobalConventions(modelBuilder);
    }

    /// <summary>Unique business keys, explicit 1:1s, the no-navigation recruiter FK, and soft-delete filters.</summary>
    private static void ConfigureKeysAndRelationships(ModelBuilder b)
    {
        // Identity
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Uuid).IsUnique();
            e.HasQueryFilter(x => x.DeletedAt == null);
            e.HasOne(x => x.CandidateProfile).WithOne(x => x.User)
                .HasForeignKey<CandidateProfile>(x => x.UserId);
        });
        b.Entity<Role>().HasIndex(x => x.Code).IsUnique();
        b.Entity<UserRole>().HasIndex(x => new { x.UserId, x.RoleId, x.CompanyId }).IsUnique();
        b.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<PasswordResetToken>().HasIndex(x => x.TokenHash).IsUnique();

        // Company
        b.Entity<Company>(e =>
        {
            e.HasIndex(x => x.CompanyCode).IsUnique();
            e.HasQueryFilter(x => x.DeletedAt == null);
        });
        b.Entity<CompanyInvitation>().HasIndex(x => x.Token).IsUnique();

        // Candidate
        b.Entity<CandidateProfile>().HasIndex(x => x.UserId).IsUnique();
        b.Entity<OnboardingSurvey>().HasIndex(x => x.UserId).IsUnique();
        b.Entity<Skill>().HasIndex(x => x.SkillCode).IsUnique();
        b.Entity<CandidateSkill>().HasIndex(x => new { x.CandidateId, x.SkillId }).IsUnique();

        // Jobs
        b.Entity<Job>(e =>
        {
            e.HasQueryFilter(x => x.DeletedAt == null);
            e.HasIndex(x => new { x.Status, x.PublishedAt });
            e.HasIndex(x => x.CompanyId);
            // RecruiterId references USERS but has no navigation; keep referential
            // integrity without cascading user deletes into job deletes.
            e.HasOne<User>().WithMany().HasForeignKey(x => x.RecruiterId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<JobSkill>().HasIndex(x => new { x.JobId, x.SkillId }).IsUnique();

        // Applications
        b.Entity<ApplicationEntity>(e =>
        {
            e.HasIndex(x => new { x.JobId, x.CandidateId }).IsUnique();
            e.HasIndex(x => x.CandidateId);
            e.HasIndex(x => new { x.JobId, x.ApplicationStatus });
            e.HasOne(x => x.Offer).WithOne(x => x.Application)
                .HasForeignKey<Offer>(x => x.ApplicationId);
        });

        // Sourcing
        b.Entity<SavedJob>().HasIndex(x => new { x.CandidateId, x.JobId }).IsUnique();

        // Communication
        b.Entity<ConversationParticipant>().HasIndex(x => new { x.ConversationId, x.UserId }).IsUnique();
        b.Entity<Notification>().HasIndex(x => new { x.UserId, x.IsRead });

        // Billing
        b.Entity<SubscriptionPlan>().HasIndex(x => x.Code).IsUnique();
        b.Entity<Invoice>().HasIndex(x => x.InvoiceNo).IsUnique();

        // Governance
        b.Entity<FeatureFlag>().HasIndex(x => x.Key).IsUnique();
        b.Entity<AuditLog>().HasIndex(x => new { x.EntityType, x.EntityId });
    }

    /// <summary>Multi-value list columns persisted as native JSON text.</summary>
    private static void ConfigureJsonColumns(ModelBuilder b)
    {
        var converter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>());

        var nullableConverter = new ValueConverter<List<string>?, string?>(
            v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => v == null ? null : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null));

        var comparer = new ValueComparer<List<string>>(
            (a, c) => (a ?? new()).SequenceEqual(c ?? new()),
            v => v == null ? 0 : v.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
            v => v.ToList());

        var nullableComparer = new ValueComparer<List<string>?>(
            (a, c) => (a ?? new()).SequenceEqual(c ?? new()),
            v => v == null ? 0 : v.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
            v => v == null ? null : v.ToList());

        var skills = b.Entity<OnboardingSurvey>().Property(x => x.SkillsKeywords).HasColumnType("json");
        skills.HasConversion(converter);
        skills.Metadata.SetValueComparer(comparer);

        var options = b.Entity<JobScreeningQuestion>().Property(x => x.Options).HasColumnType("json");
        options.HasConversion(nullableConverter);
        options.Metadata.SetValueComparer(nullableComparer);
    }

    /// <summary>
    /// Cross-entity conventions applied last: enums → VARCHAR (member name),
    /// decimals → DECIMAL(18,2). The SCREAMING_SNAKE wire format is handled at the
    /// JSON layer, so the DB keeps readable PascalCase enum values.
    /// </summary>
    private static void ApplyGlobalConventions(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var clrType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;

                if (clrType.IsEnum)
                {
                    var converterType = typeof(EnumToStringConverter<>).MakeGenericType(clrType);
                    property.SetValueConverter((ValueConverter)Activator.CreateInstance(converterType)!);
                    property.SetMaxLength(40);
                }
                else if (clrType == typeof(decimal))
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
