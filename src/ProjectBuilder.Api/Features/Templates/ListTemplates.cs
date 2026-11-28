using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Api.Features.Templates;

public static class ListTemplates
{
    internal static async Task<Ok<List<TemplateSummary>>> Handle(
        AppDbContext db, TemplateTextLocalizer texts, CancellationToken ct)
    {
        var templates = await db.Templates
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new TemplateSummary(t.Key, t.Name, t.Description, t.Steps.Count))
            .ToListAsync(ct);

        // Translate after the query: the database holds the English default.
        var localized = templates
            .Select(t => t with
            {
                Name = texts.Name(t.Key, t.Name),
                Description = texts.Description(t.Key, t.Description),
            })
            .ToList();

        return TypedResults.Ok(localized);
    }
}
