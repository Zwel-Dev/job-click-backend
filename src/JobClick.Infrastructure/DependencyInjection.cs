using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using JobClick.Application.Common.Interfaces;
using JobClick.Infrastructure.Persistence;
using JobClick.Infrastructure.Services;

namespace JobClick.Infrastructure;

/// <summary>
/// Infrastructure composition root: the MySQL (Pomelo) DbContext with
/// snake_case naming, the auth services (JWT + password hashing), the seeder,
/// and the cross-cutting plumbing (current-user, audit, error log).
/// </summary>
public static class DependencyInjection
{
    /// <summary>MySQL server version targeted at design time so migrations don't need a live DB.</summary>
    public static readonly MySqlServerVersion ServerVersion = new(new Version(8, 0, 36));

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string? connectionString)
    {
        // The job_click database is created via EF migrations. Registering the
        // context does not open a connection at startup, so the app boots even
        // before the DB exists. Fall back to a local dev string if unset.
        var cs = string.IsNullOrWhiteSpace(connectionString) || connectionString.StartsWith("REPLACE")
            ? "Server=localhost;Port=3306;Database=job_click;User=root;Password=root;TreatTinyAsBoolean=true;"
            : connectionString;

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(cs, ServerVersion)
                   .UseSnakeCaseNamingConvention()
                   // Soft-delete filters on aggregate roots intentionally don't cascade to
                   // required children (they're cascade-deleted with the parent anyway).
                   .ConfigureWarnings(w =>
                       w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<DbSeeder>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddSingleton<IAppErrorLogger, AppErrorLogger>();

        return services;
    }
}
