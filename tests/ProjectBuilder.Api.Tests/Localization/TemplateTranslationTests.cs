using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using ProjectBuilder.Api.Tests.Infrastructure;

namespace ProjectBuilder.Api.Tests.Localization;

/// <summary>
/// Every built-in template text needs a Turkish translation. If someone adds a step and
/// forgets Resources/TemplateTexts.tr.resx, this test names the missing keys.
/// </summary>
public sealed class TemplateTranslationTests(ApiFactory factory)
{
    [Fact]
    public async Task Every_built_in_template_text_has_a_turkish_translation()
    {
        var ct = TestContext.Current.CancellationToken;

        List<string> keys;
        await using (factory.CreateScope(out var db))
        {
            var templates = await db.Templates.AsNoTracking().Include(t => t.Steps).ToListAsync(ct);
            keys = templates.SelectMany(t => new[] { $"{t.Key}.name", $"{t.Key}.description" }
                .Concat(t.Steps.SelectMany(s => new[]
                {
                    $"{t.Key}.step.{s.Order}.title",
                    $"{t.Key}.step.{s.Order}.explanation",
                }))).ToList();
        }

        var localizer = factory.Services.GetRequiredService<IStringLocalizer<TemplateTexts>>();
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("tr");
            var missing = keys.Where(k => localizer[k].ResourceNotFound).ToList();

            Assert.True(missing.Count == 0, "Missing Turkish translations: " + string.Join(", ", missing));
            Assert.NotEmpty(keys);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}
