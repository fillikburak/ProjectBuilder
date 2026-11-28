using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Persistence.Seeding;

/// <summary>
/// Templates that ship with ProjectBuilder. Seeding is idempotent: a missing template is added,
/// and an existing one gets its texts synced from the definition below, so fixing a description
/// in code reaches existing databases too. Restarting never creates duplicates.
/// Placeholders: {ProjectName} is replaced when a run starts.
/// </summary>
internal static class BuiltInTemplates
{
    public static async Task SeedAsync(DbContext context, CancellationToken ct)
    {
        var db = (AppDbContext)context;
        foreach (var definition in All())
        {
            var existing = await db.Templates
                .Include(t => t.Steps)
                .FirstOrDefaultAsync(t => t.Key == definition.Key, ct);

            if (existing is null)
            {
                db.Templates.Add(definition);
            }
            else
            {
                existing.SyncTextsFrom(definition);
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<ProjectTemplate> All()
    {
        yield return DotnetAspireBlazor();
    }

    /// <summary>The setup we did by hand while building ProjectBuilder itself.</summary>
    private static ProjectTemplate DotnetAspireBlazor()
    {
        // English is the stored default. Translations: Resources/TemplateTexts.<culture>.resx,
        // keyed as "<template key>.name", "<template key>.step.<order>.title", and so on.
        var t = ProjectTemplate.Create(
            key: "dotnet-aspire-blazor",
            name: ".NET 10 + Aspire + Blazor",
            description: "Minimal API, Blazor Server UI and PostgreSQL, run together by Aspire.");

        t.AddStep("Check the environment",
            "Lists the installed .NET SDKs. Without the right SDK every later step fails.",
            "dotnet", "--list-sdks");

        t.AddStep("Git repository",
            "Git is initialized first so that every step can be saved as its own commit.",
            "git", "init -b main");

        t.AddStep("Solution",
            "Creates the solution file (.slnx) that holds all projects together.",
            "dotnet", "new sln -n {ProjectName}");

        t.AddStep("Aspire AppHost",
            "The orchestration project that starts every part of the app (API, UI, database) together.",
            "dotnet", "new aspire-apphost -n {ProjectName}.AppHost -o src/{ProjectName}.AppHost");

        t.AddStep("Service Defaults",
            "Shared project for logging, tracing, health checks and resilience, used by every service.",
            "dotnet", "new aspire-servicedefaults -n {ProjectName}.ServiceDefaults -o src/{ProjectName}.ServiceDefaults");

        t.AddStep("API project",
            "The Minimal API project that holds the business logic and database access.",
            "dotnet", "new webapi -n {ProjectName}.Api -o src/{ProjectName}.Api");

        t.AddStep("Blazor UI",
            "A Blazor app in Server interactivity mode, keeping a live connection to the browser.",
            "dotnet", "new blazor -n {ProjectName}.Web -o src/{ProjectName}.Web --interactivity Server");

        t.AddStep("Add projects to the solution",
            "The new projects are added to the solution so a single command builds them all.",
            "dotnet", "sln add src/{ProjectName}.AppHost src/{ProjectName}.ServiceDefaults src/{ProjectName}.Api src/{ProjectName}.Web");

        t.AddStep("First build",
            "Checkpoint that proves everything compiles without errors.",
            "dotnet", "build");

        return t;
    }
}
