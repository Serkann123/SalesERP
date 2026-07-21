using System.Text.Json;
using SalesERP.UI.Dtos.RestoreDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business;

public sealed class RestoreService : BaseService, IRestoreService
{
    public RestoreService(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public async Task<List<InactiveRecordDto>> GetInactiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<InactiveRecordDto>>(
            "Restore", cancellationToken) ?? [];
    }

    public async Task<(bool Success, string Message)> RestoreAsync(
        string entityType,
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync(
                $"Restore/{Uri.EscapeDataString(entityType)}/{id}", null, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var message = ReadMessage(body) ?? (response.IsSuccessStatusCode
                ? "Kayıt yeniden aktifleştirildi."
                : "Kayıt aktifleştirilemedi.");
            return (response.IsSuccessStatusCode, message);
        }
        catch (HttpRequestException)
        {
            return (false, "API bağlantısı kurulamadı. Lütfen tekrar deneyin.");
        }
    }

    private static string? ReadMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;
        try
        {
            using var json = JsonDocument.Parse(body);
            return json.RootElement.TryGetProperty("message", out var value)
                ? value.GetString()
                : null;
        }
        catch (JsonException)
        {
            return body.Trim('"');
        }
    }
}
