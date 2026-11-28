using Microsoft.Extensions.Localization;

namespace ProjectBuilder.Api;

/// <summary>
/// Marker type for the built-in template translations. .NET finds the resources by this type's
/// name: Resources/TemplateTexts.&lt;culture&gt;.resx (e.g. TemplateTexts.tr.resx).
/// </summary>
public sealed class TemplateTexts;

/// <summary>
/// Translates built-in template texts for the request's culture (from Accept-Language).
/// The English text stored in the database is the fallback, so a missing translation never breaks a page.
/// Keys: "&lt;template key&gt;.name", ".description", ".step.&lt;order&gt;.title", ".step.&lt;order&gt;.explanation".
/// </summary>
internal sealed class TemplateTextLocalizer(IStringLocalizer<TemplateTexts> localizer)
{
    public string Name(string templateKey, string fallback) =>
        Get($"{templateKey}.name", fallback);

    public string Description(string templateKey, string fallback) =>
        Get($"{templateKey}.description", fallback);

    public string StepTitle(string templateKey, int order, string fallback) =>
        Get($"{templateKey}.step.{order}.title", fallback);

    public string StepExplanation(string templateKey, int order, string fallback) =>
        Get($"{templateKey}.step.{order}.explanation", fallback);

    private string Get(string key, string fallback)
    {
        var text = localizer[key];
        return text.ResourceNotFound ? fallback : text.Value;
    }
}
