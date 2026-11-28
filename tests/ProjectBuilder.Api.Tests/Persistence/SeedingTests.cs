using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence.Seeding;
using ProjectBuilder.Api.Tests.Infrastructure;

namespace ProjectBuilder.Api.Tests.Persistence;

public sealed class SeedingTests(ApiFactory factory)
{
    [Fact]
    public async Task Seeding_again_does_not_create_duplicates()
    {
        var ct = TestContext.Current.CancellationToken;

        // The factory already seeded once while migrating; run it a second time.
        await using (factory.CreateScope(out var db))
        {
            await BuiltInTemplates.SeedAsync(db, ct);
        }

        await using (factory.CreateScope(out var db))
        {
            var count = await db.Templates.CountAsync(t => t.Key == "dotnet-aspire-blazor", ct);
            var stepCount = await db.Templates
                .Where(t => t.Key == "dotnet-aspire-blazor")
                .SelectMany(t => t.Steps)
                .CountAsync(ct);

            Assert.Equal(1, count);
            Assert.Equal(9, stepCount);
        }
    }
}
