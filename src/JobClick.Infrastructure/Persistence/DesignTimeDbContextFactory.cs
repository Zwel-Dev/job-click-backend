using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace JobClick.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> construct the context at design time without booting the
/// API host or connecting to a live database (a fixed MySQL server version is used,
/// so <c>migrations add</c> works offline). The runtime connection string still comes
/// from configuration via <see cref="DependencyInjection.AddInfrastructure"/>.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__constring")
                 ?? "Server=localhost;Port=3306;Database=job_click;User=root;Password=root;TreatTinyAsBoolean=true;";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(cs, DependencyInjection.ServerVersion)
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w =>
                w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning))
            .Options;

        return new AppDbContext(options);
    }
}
