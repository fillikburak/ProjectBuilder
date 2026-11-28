using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Api.Tests.Infrastructure;
using Testcontainers.PostgreSql;

// One factory (one PostgreSQL container, one in-memory API) shared by every test in this assembly.
[assembly: AssemblyFixture(typeof(ApiFactory))]

namespace ProjectBuilder.Api.Tests.Infrastructure;

/// <summary>
/// Runs the real API in memory against a real PostgreSQL started in Docker by Testcontainers.
/// The container is created before the first test and removed after the last one.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Same image as the AppHost uses, so tests see the same database behaviour.
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18.6").Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        // Program.cs only migrates in Development; tests run as "Testing", so migrate here.
        // Seeding (the built-in templates) runs as part of migration.
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Same key Aspire would provide: ConnectionStrings:<database name from the AppHost>.
        builder.UseSetting("ConnectionStrings:projectbuilder", _postgres.GetConnectionString());

        // Keep test output readable: no SQL or request logs unless something goes wrong.
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }

    /// <summary>A fresh DbContext for arranging or checking data directly.</summary>
    public AsyncServiceScope CreateScope(out AppDbContext db)
    {
        var scope = Services.CreateAsyncScope();
        db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return scope;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
