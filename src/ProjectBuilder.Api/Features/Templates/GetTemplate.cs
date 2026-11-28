using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Api.Features.Templates;

public static class GetTemplate
{
    internal static async Task<Results<Ok<TemplateDetail>, NotFound>> Handle(
        string key, AppDbContext db, TemplateTextLocalizer texts, CancellationToken ct)
    {
        var template = await db.Templates
            .AsNoTracking()
            .Where(t => t.Key == key.ToLowerInvariant())
            .Select(t => new TemplateDetail(
                t.Key,
                t.Name,
                t.Description,
                t.Steps
                    .OrderBy(s => s.Order)
                    .Select(s => new TemplateStepDto(s.Order, s.Title, s.Explanation, s.Executable + " " + s.Arguments))
                    .ToList()))
            .FirstOrDefaultAsync(ct);

        if (template is null)
        {
            return TypedResults.NotFound();
        }

        // Translate after the query: the database holds the English default.
        var localized = template with
        {
            Name = texts.Name(template.Key, template.Name),
            Description = texts.Description(template.Key, template.Description),
            Steps = template.Steps
                .Select(s => s with
                {
                    Title = texts.StepTitle(template.Key, s.Order, s.Title),
                    Explanation = texts.StepExplanation(template.Key, s.Order, s.Explanation),
                })
                .ToList(),
        };

        return TypedResults.Ok(localized);
    }
}
