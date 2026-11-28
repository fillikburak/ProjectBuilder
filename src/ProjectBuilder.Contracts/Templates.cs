namespace ProjectBuilder.Contracts;

/// <summary>A template as shown in a list.</summary>
public sealed record TemplateSummary(string Key, string Name, string Description, int StepCount);

/// <summary>A template with all of its steps.</summary>
public sealed record TemplateDetail(string Key, string Name, string Description, IReadOnlyList<TemplateStepDto> Steps);

/// <summary>One step of a template; <see cref="Command"/> is the executable plus its arguments.</summary>
public sealed record TemplateStepDto(int Order, string Title, string Explanation, string Command);
