using SalesERP.UI.Dtos.Authentication;
using SalesERP.UI.Dtos.IdentityDto;
using SalesERP.UI.Services.Interfaces.Business;
using System.Net; // EKLENDİ (HttpStatusCode için)
using System.Net.Http.Json;

namespace SalesERP.UI.Services.Implementations.Authentication;

public sealed class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;

    public AuthApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("SalesERPAuthAPI");
    }

    public async Task<TokenResponse?> LoginAsync(LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "auth/login",
            loginDto,
            cancellationToken
        );

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            throw new HttpRequestException("RateLimitExceeded");
        }

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TokenResponse>(
                cancellationToken: cancellationToken
            );
    }

    // RefreshAsync ve RevokeAsync metotlarına dokunmuyoruz, onlar aynen kalıyor...
    public async Task<TokenResponse?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var request = new RefreshRequest(refreshToken);

        var response = await _httpClient.PostAsJsonAsync(
            "auth/refresh",
            request,
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TokenResponse>(
                cancellationToken: cancellationToken
            );
    }

    public async Task RevokeAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var request = new RevokeRequest(refreshToken);

        await _httpClient.PostAsJsonAsync(
            "auth/revoke",
            request,
            cancellationToken
        );
    }
}