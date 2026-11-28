using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Tests.Domain;

public class ProjectTemplateTests
{
    [Fact]
    public void Create_normalizes_key_and_trims_text()
    {
        var template = ProjectTemplate.Create("  My-Template ", "  Name ", "  Description ");

        Assert.Equal("my-template", template.Key);
        Assert.Equal("Name", template.Name);
        Assert.Equal("Description", template.Description);
    }

    [Fact]
    public void AddStep_numbers_steps_in_the_order_they_are_added()
    {
        var template = ProjectTemplate.Create("t", "T", "");

        template.AddStep("First", "", "dotnet", "--info");
        template.AddStep("Second", "", "git", "status");
        template.AddStep("Third", "", "dotnet", "build");

        Assert.Equal([1, 2, 3], template.Steps.Select(s => s.Order));
        Assert.Equal(["First", "Second", "Third"], template.Steps.Select(s => s.Title));
        Assert.All(template.Steps, s => Assert.Equal(template.Id, s.TemplateId));
    }

    [Theory]
    [InlineData("", "dotnet")]
    [InlineData("Title", "")]
    public void AddStep_requires_title_and_executable(string title, string executable)
    {
        var template = ProjectTemplate.Create("t", "T", "");

        Assert.ThrowsAny<ArgumentException>(() => template.AddStep(title, "", executable, ""));
    }

    [Fact]
    public void SyncTextsFrom_copies_texts_but_never_commands_or_step_count()
    {
        var stored = ProjectTemplate.Create("t", "Old name", "Old description");
        stored.AddStep("Old title", "Old why", "dotnet", "build");

        var definition = ProjectTemplate.Create("t", "New name", "New description");
        definition.AddStep("New title", "New why", "git", "push --force");
        definition.AddStep("Extra step", "", "dotnet", "test");

        stored.SyncTextsFrom(definition);

        Assert.Equal("New name", stored.Name);
        Assert.Equal("New description", stored.Description);
        var step = Assert.Single(stored.Steps);
        Assert.Equal("New title", step.Title);
        Assert.Equal("New why", step.Explanation);
        Assert.Equal("dotnet", step.Executable);
        Assert.Equal("build", step.Arguments);
    }

    [Fact]
    public void SyncTextsFrom_rejects_a_different_template()
    {
        var stored = ProjectTemplate.Create("a", "A", "");
        var other = ProjectTemplate.Create("b", "B", "");

        Assert.Throws<ArgumentException>(() => stored.SyncTextsFrom(other));
    }
}
