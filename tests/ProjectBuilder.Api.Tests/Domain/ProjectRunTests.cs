using ProjectBuilder.Api.Domain;
using ProjectBuilder.Api.Tests.Infrastructure;

namespace ProjectBuilder.Api.Tests.Domain;

public class ProjectRunTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeProvider Clock = new FixedTimeProvider(Now);

    [Theory]
    [InlineData("MyShop")]
    [InlineData("Acme.Shop")]
    [InlineData("Shop2")]
    [InlineData("A.B.C")]
    public void Valid_project_names_are_accepted(string name)
    {
        Assert.True(ProjectRun.IsValidProjectName(name));
    }

    // The name is passed to commands like `dotnet new -n <name>`, so anything that could
    // break out of an argument (spaces, quotes, separators, paths) must be rejected.
    [Theory]
    [InlineData("")]
    [InlineData("my shop")]
    [InlineData("Shop;rm -rf /")]
    [InlineData("Shop && del *")]
    [InlineData("\"Shop\"")]
    [InlineData("../Evil")]
    [InlineData("Evil\\Path")]
    [InlineData(".Shop")]
    [InlineData("Shop.")]
    [InlineData("Shop..Api")]
    [InlineData("2Shop")]
    [InlineData("\u00C7ar\u015F\u0131")] // non-ASCII letters; escaped so the source stays ASCII
    // In .NET, `$` also matches just before a final "\n", so these must be checked explicitly.
    [InlineData("MyShop\n")]
    [InlineData("Acme.Shop\n")]
    [InlineData("MyShop\r\n")]
    [InlineData("MyShop\r")]
    [InlineData("\nMyShop")]
    [InlineData("My\nShop")]
    [InlineData("Acme.\nShop")]
    [InlineData("MyShop\0")]
    [InlineData("Shop\u0661")] // Arabic-Indic digit one: only ASCII digits are allowed
    public void Unsafe_project_names_are_rejected(string name)
    {
        Assert.False(ProjectRun.IsValidProjectName(name));
        Assert.Throws<ArgumentException>(() => ProjectRun.Create(TemplateWithSteps(1), name, @"C:\dev", Clock));
    }

    [Fact]
    public void Project_name_at_the_limit_is_accepted()
    {
        var name = new string('A', ProjectRun.ProjectNameMaxLength);

        Assert.True(ProjectRun.IsValidProjectName(name));
    }

    [Fact]
    public void Project_name_longer_than_the_limit_is_rejected()
    {
        var name = new string('A', ProjectRun.ProjectNameMaxLength + 1);

        Assert.False(ProjectRun.IsValidProjectName(name));
    }

    [Fact]
    public void Create_starts_pending_and_snapshots_every_template_step()
    {
        var template = TemplateWithSteps(3);

        var run = ProjectRun.Create(template, "MyShop", @"  C:\dev\MyShop ", Clock);

        Assert.Equal(RunStatus.Pending, run.Status);
        Assert.Equal(Now, run.CreatedAt);
        Assert.Null(run.StartedAt);
        Assert.Equal(@"C:\dev\MyShop", run.TargetDirectory);
        Assert.Equal(template.Id, run.TemplateId);

        Assert.Equal(3, run.Steps.Count);
        Assert.All(run.Steps.Zip(template.Steps), pair =>
        {
            var (stepRun, step) = pair;
            Assert.Equal(step.Order, stepRun.Order);
            Assert.Equal(step.Title, stepRun.Title);
            Assert.Equal(step.Executable, stepRun.Executable);
            Assert.Equal(step.Arguments, stepRun.Arguments);
            Assert.Equal(RunStatus.Pending, stepRun.Status);
            Assert.Equal(run.Id, stepRun.RunId);
        });
    }

    [Fact]
    public void Later_template_changes_do_not_change_an_existing_run()
    {
        var template = TemplateWithSteps(2);
        var run = ProjectRun.Create(template, "MyShop", @"C:\dev", Clock);

        template.AddStep("Added later", "", "dotnet", "test");

        Assert.Equal(3, template.Steps.Count);
        Assert.Equal(2, run.Steps.Count);
    }

    private static ProjectTemplate TemplateWithSteps(int count)
    {
        var template = ProjectTemplate.Create("test", "Test", "");
        for (var i = 1; i <= count; i++)
        {
            template.AddStep($"Step {i}", $"Why {i}", "dotnet", $"arg{i}");
        }

        return template;
    }
}
