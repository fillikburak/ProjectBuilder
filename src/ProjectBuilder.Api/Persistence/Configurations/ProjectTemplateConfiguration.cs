using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Persistence.Configurations;

internal sealed class ProjectTemplateConfiguration : IEntityTypeConfiguration<ProjectTemplate>
{
    public void Configure(EntityTypeBuilder<ProjectTemplate> template)
    {
        template.ToTable("templates");
        template.HasKey(t => t.Id);
        template.Property(t => t.Key).HasMaxLength(ProjectTemplate.KeyMaxLength);
        template.Property(t => t.Name).HasMaxLength(ProjectTemplate.NameMaxLength);
        template.Property(t => t.Description).HasMaxLength(ProjectTemplate.DescriptionMaxLength);
        template.HasIndex(t => t.Key).IsUnique();

        // Steps belong to the template: deleting a template deletes its steps.
        template.HasMany(t => t.Steps)
            .WithOne()
            .HasForeignKey(s => s.TemplateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TemplateStepConfiguration : IEntityTypeConfiguration<TemplateStep>
{
    public void Configure(EntityTypeBuilder<TemplateStep> step)
    {
        step.ToTable("template_steps");
        step.HasKey(s => s.Id);
        step.Property(s => s.Title).HasMaxLength(TemplateStep.TitleMaxLength);
        step.Property(s => s.Executable).HasMaxLength(TemplateStep.ExecutableMaxLength);
        step.HasIndex(s => new { s.TemplateId, s.Order }).IsUnique();
    }
}
