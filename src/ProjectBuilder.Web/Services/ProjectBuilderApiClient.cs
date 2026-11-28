using System.Net;
using ProjectBuilder.Contracts;

namespace ProjectBuilder.Web.Services;

/// <summary>
/// Typed client for the ProjectBuilder API. The base address is set in Program.cs
/// ("https+http://api"), and Aspire service discovery resolves "api" to the real URL.
/// </summary>
public sealed class ProjectBuilderApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<TemplateSummary>> GetTemplatesAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<TemplateSummary>>("/api/templates", ct) ?? [];

    /// <summary>Returns null when no template has this key.</summary>
    public async Task<TemplateDetail?> GetTemplateAsync(string key, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"/api/templates/{Uri.EscapeDataString(key)}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TemplateDetail>(ct);
    }
}
