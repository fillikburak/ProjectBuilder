using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ProjectTemplate> Templates => Set<ProjectTemplate>();
    public DbSet<ProjectRun> Runs => Set<ProjectRun>();

    // Picks up every IEntityTypeConfiguration<T> in Persistence/Configurations.
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
