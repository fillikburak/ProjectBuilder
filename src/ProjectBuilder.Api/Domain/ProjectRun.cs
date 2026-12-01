using System.Text.RegularExpressions;

namespace ProjectBuilder.Api.Domain;

/// <summary>
/// One execution of a template: "create MyShop in C:\dev\MyShop".
/// When created, it copies the template's steps (a snapshot), so later edits to the
/// template never change what this run's history says was executed.
/// </summary>
public sealed partial class ProjectRun
{
    public const int ProjectNameMaxLength = 100;
    public const int TargetDirectoryMaxLength = 260;

    private readonly List<StepRun> _steps = [];

    public Guid Id { get; private set; }
    public Guid TemplateId { get; private set; }
    public string ProjectName { get; private set; } = null!;
    public string TargetDirectory { get; private set; } = null!;
    public RunStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? FinishedAt { get; private set; }
    public IReadOnlyList<StepRun> Steps => _steps;

    private ProjectRun() { } // for EF Core

    public static ProjectRun Create(
        ProjectTemplate template, string projectName, string targetDirectory, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetDirectory);

        // The name ends up in command arguments (dotnet new -n <name>), so only a strict
        // .NET-style identifier is allowed: no spaces, quotes or shell characters.
        if (!IsValidProjectName(projectName))
        {
            throw new ArgumentException(
                "Project name must be PascalCase letters and digits, optionally dot-separated (e.g. MyShop or Acme.Shop).",
                nameof(projectName));
        }

        var run = new ProjectRun
        {
            Id = Guid.CreateVersion7(),
            TemplateId = template.Id,
            ProjectName = projectName,
            TargetDirectory = targetDirectory.Trim(),
            Status = RunStatus.Pending,
            CreatedAt = clock.GetUtcNow(),
        };

        foreach (var step in template.Steps.OrderBy(s => s.Order))
        {
            run._steps.Add(StepRun.FromTemplateStep(run.Id, step));
        }

        return run;
    }

    public static bool IsValidProjectName(string? name) =>
        name is { Length: > 0 and <= ProjectNameMaxLength } && ProjectNamePattern().IsMatch(name);

    // \A and \z anchor to the absolute start and end of the input. `$` would also match
    // just before a final "\n", letting "MyShop\n" through.
    [GeneratedRegex(@"\A[A-Za-z][A-Za-z0-9]*(\.[A-Za-z][A-Za-z0-9]*)*\z")]
    private static partial Regex ProjectNamePattern();
}
