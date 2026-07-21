using System.Net;
using SalesERP.UI.Dtos.Authentication;
using SalesERP.UI.Dtos.IdentityDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Authentication;

public sealed class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;

    public AuthApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("SalesERPAuthAPI");
    }

    public async Task<TokenResponse?> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "auth/login",
                loginDto,
                cancellationToken);

        if (response.StatusCode ==
            HttpStatusCode.TooManyRequests)
        {
            throw new HttpRequestException(
                "RateLimitExceeded");
        }

        if (response.StatusCode ==
            HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<TokenResponse>(
                cancellationToken:
                    cancellationToken);
    }

    public async Task<TokenResponse?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "auth/refresh",
                new RefreshRequest(refreshToken),
                cancellationToken);

        if (response.StatusCode is
            HttpStatusCode.Unauthorized or
            HttpStatusCode.BadRequest)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<TokenResponse>(
                cancellationToken:
                    cancellationToken);
    }

    public async Task RevokeAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.PostAsJsonAsync(
                "auth/revoke",
                new RevokeRequest(refreshToken),
                cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}