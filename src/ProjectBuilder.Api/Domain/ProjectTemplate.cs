namespace ProjectBuilder.Api.Domain;

/// <summary>
/// A reusable recipe for creating a project, e.g. ".NET + Aspire + Blazor".
/// It owns an ordered list of steps.
/// </summary>
public sealed class ProjectTemplate
{
    public const int KeyMaxLength = 64;
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 1000;

    private readonly List<TemplateStep> _steps = [];

    public Guid Id { get; private set; }

    /// <summary>Stable, URL-friendly identifier such as "dotnet-aspire-blazor".</summary>
    public string Key { get; private set; } = null!;

    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public IReadOnlyList<TemplateStep> Steps => _steps;

    private ProjectTemplate() { } // for EF Core

    public static ProjectTemplate Create(string key, string name, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new ProjectTemplate
        {
            Id = Guid.CreateVersion7(),
            Key = key.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
        };
    }

    /// <summary>Appends a step; its order is its position in the list (1-based).</summary>
    public TemplateStep AddStep(string title, string explanation, string executable, string arguments)
    {
        var step = TemplateStep.Create(Id, _steps.Count + 1, title, explanation, executable, arguments);
        _steps.Add(step);
        return step;
    }

    /// <summary>
    /// Copies display texts (name, description, step titles and explanations) from another
    /// definition of the same template, matching steps by order. Commands and the number of
    /// steps are deliberately left alone: changing what a template runs is not a text fix.
    /// </summary>
    public void SyncTextsFrom(ProjectTemplate definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (definition.Key != Key)
        {
            throw new ArgumentException($"Cannot sync '{Key}' from '{definition.Key}'.", nameof(definition));
        }

        Name = definition.Name;
        Description = definition.Description;

        foreach (var step in _steps)
        {
            var source = definition.Steps.FirstOrDefault(s => s.Order == step.Order);
            if (source is not null)
            {
                step.UpdateTexts(source.Title, source.Explanation);
            }
        }
    }
}
