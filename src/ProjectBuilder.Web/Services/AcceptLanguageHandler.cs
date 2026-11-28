using System.Globalization;
using System.Net.Http.Headers;

namespace ProjectBuilder.Web.Services;

/// <summary>
/// Tells the Api which language the current user sees, so it returns translated template texts.
/// Runs inside the same async flow as the page, so CurrentUICulture is the request's culture.
/// </summary>
public sealed class AcceptLanguageHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.AcceptLanguage.Clear();
        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(CultureInfo.CurrentUICulture.Name));
        return base.SendAsync(request, cancellationToken);
    }
}
