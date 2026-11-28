using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(); // telemetry, health checks, service discovery, resilience

// "projectbuilder" is the database name from the AppHost; Aspire injects its connection string
// and adds retries, a health check and tracing. snake_case keeps SQL readable in PostgreSQL.
builder.AddNpgsqlDbContext<AppDbContext>("projectbuilder",
    configureDbContextOptions: options => options.UseSnakeCaseNamingConvention());

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Convenient locally. In production, migrations run as a separate deployment step.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints(); // /health and /alive

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
