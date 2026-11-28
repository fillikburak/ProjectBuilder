namespace ProjectBuilder.Api.Tests.Infrastructure;

/// <summary>A clock that always returns the same moment, so time-based assertions are exact.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
