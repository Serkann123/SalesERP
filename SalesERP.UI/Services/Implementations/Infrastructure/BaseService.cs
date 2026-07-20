using Microsoft.AspNetCore.WebUtilities;
using SalesERP.UI.Dtos.FilteredDto;
using SalesERP.UI.ViewModels.Common;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class BaseService
    {
        protected readonly HttpClient _httpClient;

        public BaseService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        protected async Task<IPagedList<T>> GetPagedListAsync<T>(
            string endpoint,
            GridifyRequest request,
            CancellationToken cancellationToken = default)
        {
            var parameters = new Dictionary<string, string?>
            {
                ["page"] = request.Page.ToString(),
                ["pageSize"] = request.PageSize.ToString()
            };

            if (!string.IsNullOrWhiteSpace(request.Filter))
                parameters["filter"] = request.Filter;

            if (!string.IsNullOrWhiteSpace(request.OrderBy))
                parameters["orderBy"] = request.OrderBy;

            var url = QueryHelpers.AddQueryString(endpoint, parameters);
            var response = await _httpClient.GetAsync(url, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponseDto<T>>(
                cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("API yanıt vermedi.");

            return new StaticPagedList<T>(
                result.Data ?? [],
                request.Page,
                request.PageSize,
                result.TotalCount);
        }
    }
}