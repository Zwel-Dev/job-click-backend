using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Entities;
using JobClick.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace JobClick.Infrastructure.Persistence;

/// <summary>
/// Idempotent reference-data seeding: the six platform roles, the three
/// subscription plans (Project_Doc §11), and an optional bootstrap platform
/// admin (from <c>Bootstrap:AdminEmail</c>/<c>Bootstrap:AdminPassword</c>).
/// Run on startup after migrations.
/// </summary>
public class DbSeeder
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IConfiguration _config;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(AppDbContext db, IPasswordHasher hasher, IConfiguration config, ILogger<DbSeeder> logger)
    {
        _db = db; _hasher = hasher; _config = config; _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedRolesAsync(ct);
        await SeedPlansAsync(ct);
        await SeedBootstrapAdminAsync(ct);
    }

    private async Task SeedRolesAsync(CancellationToken ct)
    {
        var existing = await _db.Roles.Select(r => r.Code).ToListAsync(ct);
        var names = new Dictionary<RoleCode, string>
        {
            [RoleCode.PlatformAdmin] = "Platform Admin",
            [RoleCode.CompanyAdmin] = "Company Admin",
            [RoleCode.RecruitmentManager] = "Recruitment Manager",
            [RoleCode.Recruiter] = "Recruiter",
            [RoleCode.HiringManager] = "Hiring Manager",
            [RoleCode.Candidate] = "Candidate",
        };

        foreach (var (code, name) in names)
        {
            if (existing.Contains(code)) continue;
            _db.Roles.Add(new Role { Code = code, Name = name });
        }

        if (_db.ChangeTracker.HasChanges())
        {
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Seeded platform roles.");
        }
    }

    private async Task SeedPlansAsync(CancellationToken ct)
    {
        if (await _db.SubscriptionPlans.AnyAsync(ct)) return;

        _db.SubscriptionPlans.AddRange(
            new SubscriptionPlan
            {
                Code = "free", Name = "Free", Price = 0, Currency = "USD", BillingCycle = BillingCycle.Monthly,
                MaxJobs = 3, MaxRecruiters = 1, CandidateSearch = false, Active = true,
                Features = new List<SubscriptionPlanFeature>
                {
                    new() { Feature = "Limited job posts" },
                    new() { Feature = "Basic search" },
                    new() { Feature = "Basic analytics" },
                },
            },
            new SubscriptionPlan
            {
                Code = "business", Name = "Business", Price = 99, Currency = "USD", BillingCycle = BillingCycle.Monthly,
                MaxJobs = 25, MaxRecruiters = 10, CandidateSearch = true, Active = true,
                Features = new List<SubscriptionPlanFeature>
                {
                    new() { Feature = "More job posts" },
                    new() { Feature = "Candidate search" },
                    new() { Feature = "Advanced analytics" },
                    new() { Feature = "Talent pool" },
                },
            },
            new SubscriptionPlan
            {
                Code = "enterprise", Name = "Enterprise", Price = 299, Currency = "USD", BillingCycle = BillingCycle.Monthly,
                MaxJobs = int.MaxValue, MaxRecruiters = int.MaxValue, CandidateSearch = true, Active = true,
                Features = new List<SubscriptionPlanFeature>
                {
                    new() { Feature = "Unlimited jobs" },
                    new() { Feature = "Full ATS features" },
                    new() { Feature = "Team management" },
                    new() { Feature = "API access" },
                    new() { Feature = "Advanced reporting" },
                },
            });

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded subscription plans.");
    }

    /// <summary>Creates a platform admin from config when a password is supplied and none exists yet.</summary>
    private async Task SeedBootstrapAdminAsync(CancellationToken ct)
    {
        var password = _config["Bootstrap:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password)) return;

        var email = (_config["Bootstrap:AdminEmail"] ?? "admin@jobclick.local").Trim().ToLowerInvariant();
        if (await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email, ct)) return;

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Code == RoleCode.PlatformAdmin, ct);
        if (role is null) return;

        var admin = new User
        {
            Email = email,
            FullName = "Platform Admin",
            PasswordHash = _hasher.Hash(password),
            Status = UserStatus.Active,
            EmailVerified = true,
        };
        admin.UserRoles.Add(new UserRole { Role = role, CreatedAt = DateTime.UtcNow });
        _db.Users.Add(admin);

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded bootstrap platform admin {Email}.", email);
    }
}
