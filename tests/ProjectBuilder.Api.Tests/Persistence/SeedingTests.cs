using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence.Seeding;
using ProjectBuilder.Api.Tests.Infrastructure;

namespace ProjectBuilder.Api.Tests.Persistence;

/// <summary>
/// These tests change shared built-in data, so they must not overlap with tests that read it.
/// xUnit runs a collection with DisableParallelization on its own, after the parallel ones.
/// </summary>
[CollectionDefinition(nameof(SharedDataWrites), DisableParallelization = true)]
public sealed class SharedDataWrites;

[Collection(nameof(SharedDataWrites))]
public sealed class SeedingTests(ApiFactory factory)
{
    private const string BuiltInKey = "dotnet-aspire-blazor";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Seeding_again_does_not_create_duplicates()
    {
        // The factory already seeded once while migrating; run it a second time.
        await using (factory.CreateScope(out var db))
        {
            await BuiltInTemplates.SeedAsync(db, Ct);
        }

        await using (factory.CreateScope(out var db))
        {
            var count = await db.Templates.CountAsync(t => t.Key == BuiltInKey, Ct);
            var stepCount = await db.Templates
                .Where(t => t.Key == BuiltInKey)
                .SelectMany(t => t.Steps)
                .CountAsync(Ct);

            Assert.Equal(1, count);
            Assert.Equal(9, stepCount);
        }
    }

    [Fact]
    public async Task Seeding_restores_built_in_texts_that_changed_in_the_database()
    {
        // Simulate an old database: texts differ from the definition in code.
        await using (factory.CreateScope(out var db))
        {
            await db.Database.ExecuteSqlAsync(
                $"UPDATE template_steps SET title = 'stale title' WHERE \"order\" = 1", Ct);
            await db.Database.ExecuteSqlAsync(
                $"UPDATE templates SET description = 'stale description' WHERE key = {BuiltInKey}", Ct);
        }

        await using (factory.CreateScope(out var db))
        {
            await BuiltInTemplates.SeedAsync(db, Ct);
        }

        await using (factory.CreateScope(out var db))
        {
            var template = await db.Templates.Include(t => t.Steps).SingleAsync(t => t.Key == BuiltInKey, Ct);
            Assert.Equal("Check the environment", template.Steps.Single(s => s.Order == 1).Title);
            Assert.StartsWith("Minimal API", template.Description);
        }
    }
}
