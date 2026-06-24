using JobClick.Domain.Entities;
using Microsoft.EntityFrameworkCore;
// 'Application' the entity collides with the 'JobClick.Application' namespace — alias it.
using ApplicationEntity = JobClick.Domain.Entities.Application;

namespace JobClick.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the EF Core context so Application handlers depend on the
/// data model, not the Infrastructure implementation. Exposes every aggregate's
/// <see cref="DbSet{TEntity}"/>; Infrastructure's <c>AppDbContext</c> implements it.
/// </summary>
public interface IAppDbContext
{
    // Identity & auth
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<VerificationToken> VerificationTokens { get; }
    DbSet<PasswordResetToken> PasswordResetTokens { get; }

    // Company
    DbSet<Company> Companies { get; }
    DbSet<CompanyLocation> CompanyLocations { get; }
    DbSet<Department> Departments { get; }
    DbSet<CompanyVerification> CompanyVerifications { get; }
    DbSet<VerificationDocument> VerificationDocuments { get; }
    DbSet<CompanyInvitation> CompanyInvitations { get; }

    // Candidate
    DbSet<CandidateProfile> CandidateProfiles { get; }
    DbSet<CandidatePreferredTitle> CandidatePreferredTitles { get; }
    DbSet<CandidatePreferredLocation> CandidatePreferredLocations { get; }
    DbSet<CandidatePreferredEmploymentType> CandidatePreferredEmploymentTypes { get; }
    DbSet<Skill> Skills { get; }
    DbSet<SkillAlias> SkillAliases { get; }
    DbSet<CandidateSkill> CandidateSkills { get; }
    DbSet<CandidateExperience> CandidateExperiences { get; }
    DbSet<CandidateEducation> CandidateEducations { get; }
    DbSet<CandidateCertification> CandidateCertifications { get; }
    DbSet<CandidatePortfolio> CandidatePortfolios { get; }
    DbSet<Resume> Resumes { get; }
    DbSet<OnboardingSurvey> OnboardingSurveys { get; }
    DbSet<CandidateProfileView> CandidateProfileViews { get; }

    // Jobs
    DbSet<Job> Jobs { get; }
    DbSet<JobSkill> JobSkills { get; }
    DbSet<JobBenefit> JobBenefits { get; }
    DbSet<JobLocation> JobLocations { get; }
    DbSet<JobScreeningQuestion> JobScreeningQuestions { get; }
    DbSet<JobApprovalHistory> JobApprovalHistories { get; }
    DbSet<JobView> JobViews { get; }

    // Applications
    DbSet<ApplicationEntity> Applications { get; }
    DbSet<ApplicationStatusHistory> ApplicationStatusHistories { get; }
    DbSet<ApplicationScreeningAnswer> ApplicationScreeningAnswers { get; }
    DbSet<ApplicationNote> ApplicationNotes { get; }
    DbSet<ApplicationTag> ApplicationTags { get; }
    DbSet<Interview> Interviews { get; }
    DbSet<Interviewer> Interviewers { get; }
    DbSet<Assessment> Assessments { get; }
    DbSet<Offer> Offers { get; }

    // Sourcing
    DbSet<TalentPool> TalentPools { get; }
    DbSet<TalentPoolCandidate> TalentPoolCandidates { get; }
    DbSet<SavedJob> SavedJobs { get; }

    // Recommendation
    DbSet<JobMatchScore> JobMatchScores { get; }
    DbSet<CandidateMatchScore> CandidateMatchScores { get; }
    DbSet<SearchHistory> SearchHistories { get; }
    DbSet<RecommendationLog> RecommendationLogs { get; }

    // Communication
    DbSet<Conversation> Conversations { get; }
    DbSet<ConversationParticipant> ConversationParticipants { get; }
    DbSet<Message> Messages { get; }
    DbSet<MessageAttachment> MessageAttachments { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<NotificationPreference> NotificationPreferences { get; }

    // Billing
    DbSet<SubscriptionPlan> SubscriptionPlans { get; }
    DbSet<SubscriptionPlanFeature> SubscriptionPlanFeatures { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<PaymentMethod> PaymentMethods { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Invoice> Invoices { get; }

    // Governance
    DbSet<FraudSignal> FraudSignals { get; }
    DbSet<FeatureFlag> FeatureFlags { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<ActivityLog> ActivityLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
