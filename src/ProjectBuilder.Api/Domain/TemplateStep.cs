namespace ProjectBuilder.Api.Domain;

/// <summary>
/// One step of a template: what it does, why, and the command that performs it.
/// Commands come only from templates defined on the server, never from the UI.
/// </summary>
public sealed class TemplateStep
{
    public const int TitleMaxLength = 200;
    public const int ExecutableMaxLength = 100;

    public Guid Id { get; private set; }
    public Guid TemplateId { get; private set; }
    public int Order { get; private set; }
    public string Title { get; private set; } = null!;

    /// <summary>The "why" shown to the user next to the step.</summary>
    public string Explanation { get; private set; } = null!;

    /// <summary>Program to run, e.g. "dotnet" or "git".</summary>
    public string Executable { get; private set; } = null!;

    /// <summary>Arguments; may contain placeholders such as {ProjectName}.</summary>
    public string Arguments { get; private set; } = null!;

    private TemplateStep() { } // for EF Core

    internal static TemplateStep Create(
        Guid templateId, int order, string title, string explanation, string executable, string arguments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(executable);
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);

        return new TemplateStep
        {
            Id = Guid.CreateVersion7(),
            TemplateId = templateId,
            Order = order,
            Title = title.Trim(),
            Explanation = explanation?.Trim() ?? string.Empty,
            Executable = executable.Trim(),
            Arguments = arguments?.Trim() ?? string.Empty,
        };
    }

    internal void UpdateTexts(string title, string explanation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title.Trim();
        Explanation = explanation?.Trim() ?? string.Empty;
    }
}
