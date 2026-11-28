using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ProjectBuilder.Api.Tests.Infrastructure;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Api.Tests.Features;

public sealed class TemplateEndpointsTests(ApiFactory factory)
{
    private const string BuiltInKey = "dotnet-aspire-blazor";

    private readonly HttpClient _client = factory.CreateClient();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task List_includes_the_built_in_template()
    {
        var templates = await _client.GetFromJsonAsync<List<TemplateSummary>>("/api/templates", Ct);

        var builtIn = Assert.Single(templates!, t => t.Key == BuiltInKey);
        Assert.Equal(".NET 10 + Aspire + Blazor", builtIn.Name);
        Assert.Equal(9, builtIn.StepCount);
    }

    [Fact]
    public async Task Get_returns_steps_in_order_with_full_commands()
    {
        var template = await _client.GetFromJsonAsync<TemplateDetail>($"/api/templates/{BuiltInKey}", Ct);

        Assert.NotNull(template);
        Assert.Equal(Enumerable.Range(1, 9), template.Steps.Select(s => s.Order));
        Assert.Equal("dotnet --list-sdks", template.Steps[0].Command);
        Assert.Equal("dotnet build", template.Steps[^1].Command);
        Assert.All(template.Steps, s => Assert.False(string.IsNullOrWhiteSpace(s.Explanation)));
    }

    [Fact]
    public async Task Get_without_a_language_returns_english()
    {
        var template = await _client.GetFromJsonAsync<TemplateDetail>($"/api/templates/{BuiltInKey}", Ct);

        Assert.Equal("Check the environment", template!.Steps[0].Title);
        Assert.Equal("Minimal API, Blazor Server UI and PostgreSQL, run together by Aspire.", template.Description);
    }

    [Fact]
    public async Task Get_in_turkish_returns_translated_texts_and_unchanged_commands()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/templates/{BuiltInKey}");
        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("tr"));

        var response = await _client.SendAsync(request, Ct);
        var template = await response.Content.ReadFromJsonAsync<TemplateDetail>(Ct);

        // "Ortam kontrolu" with u-umlaut, "Ilk derleme" with dotted capital I (escaped: source stays ASCII).
        Assert.Equal("Ortam kontrol\u00FC", template!.Steps[0].Title);
        Assert.Equal("\u0130lk derleme", template.Steps[^1].Title);
        Assert.Equal("dotnet --list-sdks", template.Steps[0].Command);
    }

    [Fact]
    public async Task List_in_turkish_translates_the_description()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/templates");
        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("tr"));

        var response = await _client.SendAsync(request, Ct);
        var templates = await response.Content.ReadFromJsonAsync<List<TemplateSummary>>(Ct);

        var builtIn = Assert.Single(templates!, t => t.Key == BuiltInKey);
        Assert.StartsWith("Minimal API, Blazor Server aray\u00FCz\u00FC", builtIn.Description);
    }

    [Fact]
    public async Task Get_ignores_the_case_of_the_key()
    {
        var response = await _client.GetAsync($"/api/templates/{BuiltInKey.ToUpperInvariant()}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_unknown_key_returns_404()
    {
        var response = await _client.GetAsync("/api/templates/does-not-exist", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
