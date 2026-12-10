using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace AdminApp.Services;

/// <summary>
/// Adds the current user's JWT to server-to-server API requests.
/// The token is attached per request; it is never stored on shared HttpClient headers.
/// </summary>
public sealed class SessionTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionTokenHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        var token = session?.GetString("AccessToken") ?? session?.GetString("TokenCheck");

        if (!string.IsNullOrWhiteSpace(token) && request.Headers.Authorization == null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
