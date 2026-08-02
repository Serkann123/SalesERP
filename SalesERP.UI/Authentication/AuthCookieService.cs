using SalesERP.UI.Dtos.Authentication;

namespace SalesERP.UI.Authentication;

public sealed class AuthCookieService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public AuthCookieService(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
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

    private CookieOptions CreateCookieOptions(
        DateTime expiresAtUtc)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = _configuration.GetValue(
                "Deployment:SecureCookies", true),
            SameSite = SameSiteMode.Strict,
            Expires = new DateTimeOffset(expiresAtUtc),
            IsEssential = true,
            Path = "/"
        };
    }
}
