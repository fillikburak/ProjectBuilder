using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ProjectBuilder.Api.Persistence;

/// <summary>
/// Used only by `dotnet ef` when creating migrations. It never connects, so the placeholder
/// connection string is fine. At runtime, Aspire provides the real connection string.
/// Keep its options in sync with Program.cs (provider and naming convention).
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=projectbuilder_design")
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }
}
