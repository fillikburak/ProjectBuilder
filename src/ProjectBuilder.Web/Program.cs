using Microsoft.AspNetCore.Localization;
using ProjectBuilder.Web.Components;
using ProjectBuilder.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(); // telemetry, health checks, service discovery, resilience

// UI strings: English in code (the key and fallback), translations in Resources/*.resx.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// "api" is the resource name from the AppHost. "https+http" prefers HTTPS and falls back to HTTP.
// The handler forwards the user's language so the Api returns translated template texts.
builder.Services.AddTransient<AcceptLanguageHandler>();
builder.Services.AddHttpClient<ProjectBuilderApiClient>(client =>
        client.BaseAddress = new Uri("https+http://api"))
    .AddHttpMessageHandler<AcceptLanguageHandler>();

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

// Turkish by default. The browser's language is deliberately ignored (an English Windows would
// otherwise switch the UI); "?culture=en" switches language and the cookie remembers the choice.
string[] cultures = ["tr", "en"];
app.UseRequestLocalization(options =>
{
    options.SetDefaultCulture("tr").AddSupportedCultures(cultures).AddSupportedUICultures(cultures);
    options.RequestCultureProviders =
    [
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider(),
    ];
});
app.Use(async (context, next) =>
{
    // Remember a "?culture=" choice in the standard localization cookie.
    if (context.Request.Query.TryGetValue("culture", out var culture) && cultures.Contains(culture.ToString()))
    {
        context.Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture.ToString())),
            new CookieOptions { MaxAge = TimeSpan.FromDays(365), IsEssential = true, SameSite = SameSiteMode.Lax });
    }

    await next();
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapDefaultEndpoints(); // /health and /alive

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
