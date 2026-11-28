using ProjectBuilder.Web.Components;
using ProjectBuilder.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(); // telemetry, health checks, service discovery, resilience

// "api" is the resource name from the AppHost. "https+http" prefers HTTPS and falls back to HTTP.
builder.Services.AddHttpClient<ProjectBuilderApiClient>(client =>
    client.BaseAddress = new Uri("https+http://api"));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapDefaultEndpoints(); // /health and /alive

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
