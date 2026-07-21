using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using System.Text.Json;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public abstract class BaseCrudService<TResultDto, TCreateDto, TUpdateDto> : BaseService, IBaseCrudService<TResultDto, TCreateDto, TUpdateDto>
        where TResultDto : class
        where TUpdateDto : class
    {
        protected readonly string _controllerName;
        public string? LastErrorMessage { get; private set; }

        protected BaseCrudService(IHttpClientFactory httpClientFactory, string controllerName)
            : base(httpClientFactory)
        {
            _controllerName = controllerName;
        }

        public virtual Task<IPagedList<TResultDto>> GetAllAsync(GridifyRequest request)
            => GetPagedListAsync<TResultDto>(_controllerName, request);

        public virtual async Task<List<TResultDto>> GetAllAsync()
        {
            var result = await GetPagedListAsync<TResultDto>(_controllerName,
                new GridifyRequest { Page = 1, PageSize = 100 });
            return result.ToList();
        }

        public virtual async Task<TUpdateDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            var response = await _httpClient.GetAsync($"{_controllerName}/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TUpdateDto>();
        }

        public virtual Task<(bool ok, HttpResponseMessage? response)> CreateAsync(
            TCreateDto createDto)
            => ExecuteAsync(() => _httpClient.PostAsJsonAsync(_controllerName, createDto));

        public virtual Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(
            TUpdateDto updateDto)
            => ExecuteAsync(() => _httpClient.PutAsJsonAsync(_controllerName, updateDto));

        public virtual async Task<bool> DeleteAsync(int id)
        {
            LastErrorMessage = null;

            if (id <= 0)
            {
                LastErrorMessage = "Geçersiz kayıt bilgisi.";
                return false;
            }

            try
            {
                var response = await _httpClient.DeleteAsync($"{_controllerName}/{id}");
                if (response.IsSuccessStatusCode)
                    return true;

                LastErrorMessage = await ReadErrorMessageAsync(response) ?? "Kayıt silinemedi.";
                return false;
            }
            catch (HttpRequestException)
            {
                LastErrorMessage = "API bağlantısı kurulamadı. Lütfen tekrar deneyin.";
                return false;
            }
        }

        protected async Task<(bool ok, HttpResponseMessage? response)> ExecuteAsync(
            Func<Task<HttpResponseMessage>> request)
        {
            LastErrorMessage = null;

            try
            {
                var response = await request();
                return response.IsSuccessStatusCode ? (true, null) : (false, response);
            }
            catch (HttpRequestException)
            {
                LastErrorMessage = "API bağlantısı kurulamadı. Lütfen tekrar deneyin.";
                return (false, null);
            }
        }

        protected static async Task<string?> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
                return null;

            var trimmed = body.Trim();
            if (!trimmed.StartsWith('{') && !trimmed.StartsWith('['))
                return trimmed.Trim('"');

            try
            {
                using var json = JsonDocument.Parse(trimmed);
                var root = json.RootElement;

                foreach (var propertyName in new[] { "message", "detail", "title" })
                {
                    if (root.TryGetProperty(propertyName, out var value) &&
                        value.ValueKind == JsonValueKind.String &&
                        !string.IsNullOrWhiteSpace(value.GetString()))
                        return value.GetString();
                }

                if (root.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    foreach (var property in errors.EnumerateObject())
                    {
                        if (property.Value.ValueKind != JsonValueKind.Array)
                            continue;

                        var first = property.Value.EnumerateArray().FirstOrDefault();
                        if (first.ValueKind == JsonValueKind.String)
                            return first.GetString();
                    }
                }
            }
            catch (JsonException)
            {
                // Bilinmeyen JSON cevaplarında güvenli varsayılan mesaj kullanılır.
            }

            return null;
        }
    }
}
