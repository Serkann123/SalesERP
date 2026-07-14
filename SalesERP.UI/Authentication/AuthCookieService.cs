using SalesERP.UI.Dtos.Authentication;

namespace SalesERP.UI.Authentication;

public sealed class AuthCookieService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthCookieService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void WriteTokenCookies(TokenResponse tokenResponse)
    {
        var response = _httpContextAccessor.HttpContext!.Response;

        response.Cookies.Append(
            AuthCookieNames.AccessToken,
            tokenResponse.AccessToken,
            CreateCookieOptions(
                tokenResponse.AccessTokenExpiresAtUtc
            )
        );

        response.Cookies.Append(
            AuthCookieNames.RefreshToken,
            tokenResponse.RefreshToken,
            CreateCookieOptions(
                tokenResponse.RefreshTokenExpiresAtUtc
            )
        );
    }

    public string? GetAccessToken()
    {
        return _httpContextAccessor
            .HttpContext?
            .Request
            .Cookies[AuthCookieNames.AccessToken];
    }

    public string? GetRefreshToken()
    {
        return _httpContextAccessor
            .HttpContext?
            .Request
            .Cookies[AuthCookieNames.RefreshToken];
    }

    public void DeleteTokenCookies()
    {
        var response = _httpContextAccessor
            .HttpContext!
            .Response;

        response.Cookies.Delete(
            AuthCookieNames.AccessToken
        );

        response.Cookies.Delete(
            AuthCookieNames.RefreshToken
        );
    }

    private static CookieOptions CreateCookieOptions(
        DateTime expiresAtUtc)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = new DateTimeOffset(expiresAtUtc),
            IsEssential = true,
            Path = "/"
        };
    }
}