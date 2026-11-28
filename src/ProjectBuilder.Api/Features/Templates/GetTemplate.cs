using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Api.Features.Templates;

public static class GetTemplate
{
    internal static async Task<Results<Ok<TemplateDetail>, NotFound>> Handle(
        string key, AppDbContext db, CancellationToken ct)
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

        return template is null ? TypedResults.NotFound() : TypedResults.Ok(template);
    }
}
