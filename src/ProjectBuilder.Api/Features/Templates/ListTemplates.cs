using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Api.Features.Templates;

public static class ListTemplates
{
    internal static async Task<Ok<List<TemplateSummary>>> Handle(AppDbContext db, CancellationToken ct)
    {
        var templates = await db.Templates
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new TemplateSummary(t.Key, t.Name, t.Description, t.Steps.Count))
            .ToListAsync(ct);

        return TypedResults.Ok(templates);
    }
}
