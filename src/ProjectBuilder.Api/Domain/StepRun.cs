namespace ProjectBuilder.Api.Domain;

/// <summary>
/// The record of one step inside a run: a copy of what was planned, plus what happened.
/// </summary>
public sealed class StepRun
{
    public Guid Id { get; private set; }
    public Guid RunId { get; private set; }
    public int Order { get; private set; }

    // Snapshot of the template step at the moment the run was created.
    public string Title { get; private set; } = null!;
    public string Executable { get; private set; } = null!;
    public string Arguments { get; private set; } = null!;

    // What actually happened.
    public RunStatus Status { get; private set; }
    public int? ExitCode { get; private set; }
    public string Output { get; private set; } = string.Empty;
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? FinishedAt { get; private set; }

    private StepRun() { } // for EF Core

    internal static StepRun FromTemplateStep(Guid runId, TemplateStep step) => new()
    {
        Id = Guid.CreateVersion7(),
        RunId = runId,
        Order = step.Order,
        Title = step.Title,
        Executable = step.Executable,
        Arguments = step.Arguments,
        Status = RunStatus.Pending,
    };
}
