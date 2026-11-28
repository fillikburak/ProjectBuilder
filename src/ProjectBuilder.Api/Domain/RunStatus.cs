namespace ProjectBuilder.Api.Domain;

/// <summary>Lifecycle of a run and of each of its steps.</summary>
public enum RunStatus
{
    Pending,
    Running,
    Succeeded,
    Failed,
    Cancelled,
}
