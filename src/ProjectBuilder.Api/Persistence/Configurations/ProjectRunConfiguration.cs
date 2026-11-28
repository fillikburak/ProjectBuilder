using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Persistence.Configurations;

internal sealed class ProjectRunConfiguration : IEntityTypeConfiguration<ProjectRun>
{
    public void Configure(EntityTypeBuilder<ProjectRun> run)
    {
        run.ToTable("runs");
        run.HasKey(r => r.Id);
        run.Property(r => r.ProjectName).HasMaxLength(ProjectRun.ProjectNameMaxLength);
        run.Property(r => r.TargetDirectory).HasMaxLength(ProjectRun.TargetDirectoryMaxLength);
        run.Property(r => r.Status).HasConversion<string>().HasMaxLength(20); // readable in SQL

        // A run keeps pointing at its template, but a template that has runs cannot be deleted.
        run.HasOne<ProjectTemplate>()
            .WithMany()
            .HasForeignKey(r => r.TemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        run.HasMany(r => r.Steps)
            .WithOne()
            .HasForeignKey(s => s.RunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class StepRunConfiguration : IEntityTypeConfiguration<StepRun>
{
    public void Configure(EntityTypeBuilder<StepRun> step)
    {
        step.ToTable("step_runs");
        step.HasKey(s => s.Id);
        step.Property(s => s.Title).HasMaxLength(TemplateStep.TitleMaxLength);
        step.Property(s => s.Executable).HasMaxLength(TemplateStep.ExecutableMaxLength);
        step.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
        step.HasIndex(s => new { s.RunId, s.Order }).IsUnique();
    }
}
