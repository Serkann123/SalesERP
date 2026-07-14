using SalesERP.UI.Services.Interfaces.Business;
using System.IdentityModel.Tokens.Jwt;

namespace SalesERP.UI.Authentication;

public sealed class TokenRefreshMiddleware
{
    private readonly RequestDelegate _next;

    public TokenRefreshMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IAuthApiService authApiService,
        AuthCookieService authCookieService)
    {
        if (ShouldSkip(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var accessToken = context.Request.Cookies[AuthCookieNames.AccessToken];

        var refreshToken = context.Request.Cookies[AuthCookieNames.RefreshToken];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            await _next(context);
            return;
        }

        if (IsExpiredOrNearExpiry(accessToken))
        {
            var newTokenPair = await authApiService.RefreshAsync(
                    refreshToken,
                    context.RequestAborted
                );

            if (newTokenPair is null)
            {
                authCookieService.DeleteTokenCookies();
            }
            else
            {
                authCookieService.WriteTokenCookies(newTokenPair);

                // Aynı request içerisinde JwtBearer yeni tokenı görebilsin.
                context.Request.Headers.Authorization = $"Bearer {newTokenPair.AccessToken}";
            }
        }

        await _next(context);
    }

    private static bool IsExpiredOrNearExpiry(
        string? accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return true;

        try
        {
            var handler = new JwtSecurityTokenHandler();

            var jwtToken = handler.ReadJwtToken(accessToken);

            return jwtToken.ValidTo <= DateTime.UtcNow.AddSeconds(30);
        }
        catch
        {
            return true;
        }
    }

    private static bool ShouldSkip(PathString path)
    {
        return path.StartsWithSegments("/Admin/Login")
               || path.StartsWithSegments("/css")
               || path.StartsWithSegments("/js")
               || path.StartsWithSegments("/lib")
               || path.StartsWithSegments("/images")
               || path.StartsWithSegments("/favicon");
    }
}