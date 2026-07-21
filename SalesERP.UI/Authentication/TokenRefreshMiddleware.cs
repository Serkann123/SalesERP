using System.IdentityModel.Tokens.Jwt;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Authentication;

public sealed class TokenRefreshMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenRefreshMiddleware> _logger;

    public TokenRefreshMiddleware(
        RequestDelegate next,
        ILogger<TokenRefreshMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IAuthApiService authApiService,
        AuthCookieService authCookieService,
        TokenRefreshCoordinator refreshCoordinator)
    {
        if (ShouldSkip(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var accessToken =
            context.Request.Cookies[
                AuthCookieNames.AccessToken];

        var refreshToken =
            context.Request.Cookies[
                AuthCookieNames.RefreshToken];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            await _next(context);
            return;
        }

        if (IsExpiredOrNearExpiry(accessToken))
        {
            try
            {
                var newTokenPair =
                    await refreshCoordinator.RefreshAsync(
                        refreshToken,
                        () => authApiService.RefreshAsync(
                            refreshToken,
                            context.RequestAborted));

                if (newTokenPair is null)
                {
                    authCookieService.DeleteTokenCookies();
                }
                else
                {
                    authCookieService.WriteTokenCookies(
                        newTokenPair);

                    // JwtBearer aynı request içinde yeni
                    // access tokenı doğrulayabilsin.
                    context.Request.Headers.Authorization =
                        $"Bearer {newTokenPair.AccessToken}";
                }
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                return;
            }
            catch (HttpRequestException exception)
            {
                // API 500, 429 veya bağlantı sorunu nedeniyle
                // geçerli refresh cookie silinmez.
                _logger.LogWarning(
                    exception,
                    "Access token yenilenemedi.");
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

            var jwtToken =
                handler.ReadJwtToken(accessToken);

            return jwtToken.ValidTo <=
                   DateTime.UtcNow.AddSeconds(30);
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