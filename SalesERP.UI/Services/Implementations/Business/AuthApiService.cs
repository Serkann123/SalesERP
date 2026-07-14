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

    public async Task<TokenResponse?> LoginAsync(LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "auth/login",
            loginDto,
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TokenResponse>(
                cancellationToken: cancellationToken
            );
    }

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