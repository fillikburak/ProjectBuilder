using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Features.Templates;
using ProjectBuilder.Api.Persistence;
using ProjectBuilder.Api.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(); // telemetry, health checks, service discovery, resilience

// "projectbuilder" is the database name from the AppHost; Aspire injects its connection string
// and adds retries, a health check and tracing. snake_case keeps SQL readable in PostgreSQL.
// The seeding callback runs right after migrations are applied.
builder.AddNpgsqlDbContext<AppDbContext>("projectbuilder",
    configureDbContextOptions: options => options
        .UseSnakeCaseNamingConvention()
        .UseAsyncSeeding((context, _, ct) => BuiltInTemplates.SeedAsync(context, ct)));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Convenient locally. In production, migrations run as a separate deployment step.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

// No UseHttpsRedirection: the API is only called by the Web app on this machine.

app.MapDefaultEndpoints(); // /health and /alive
app.MapTemplateEndpoints();

await app.RunAsync();

// Lets WebApplicationFactory<Program> find the entry point from the test project.
public partial class Program;
