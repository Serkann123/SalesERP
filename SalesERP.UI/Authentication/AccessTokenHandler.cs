using System.Net.Http.Headers;

namespace SalesERP.UI.Authentication;

public sealed class AccessTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AccessTokenHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;

        string? accessToken = null;

        var authorizationHeader =
            httpContext?.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrWhiteSpace(
                authorizationHeader) &&
            authorizationHeader.StartsWith(
                "Bearer ",
                StringComparison.OrdinalIgnoreCase))
        {
            accessToken = authorizationHeader["Bearer ".Length..].Trim();
        }

        // Header yoksa cookie'deki tokenı kullan.
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            accessToken = httpContext?.Request.Cookies[AuthCookieNames.AccessToken];
        }

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);
        }

        return base.SendAsync(request, cancellationToken);
    }
}