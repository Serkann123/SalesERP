using SalesERP.UI.Dtos.FilteredDto;
using SalesERP.UI.ViewModel.Comon;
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
            BaseFilterRequest req,
            Func<string, string>? urlBuilder = null)
        {
            var url = $"{endpoint}?Search={req.Search}&Page={req.Page}&PageSize={req.PageSize}";

            if (req.SearchFields != null)
                foreach (var field in req.SearchFields)
                    url += $"&SearchFields={field}";

            // Ekstra parametreler varsa uygula (City, District, vb.)
            if (urlBuilder != null)
                url = urlBuilder(url);

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return new StaticPagedList<T>([], req.Page, req.PageSize, 0);

            var result = await response.Content.ReadFromJsonAsync<ApiResponseDto<T>>()
                         ?? throw new InvalidOperationException("API yanıt vermedi.");

            return new StaticPagedList<T>(
                result.Data ?? [],
                req.Page,
                req.PageSize,
                result.TotalCount);
        }

        // ─── FieldSales için yardımcı — sadece URL farkını tanımlar ──────────
        protected Task<IPagedList<T>> GetFieldSalesPagedListAsync<T, TFilter>(
            string endpoint,
            TFilter req,
            Func<string, string>? extraParams = null)
            where TFilter : BaseFilterRequest
        {
            return GetPagedListAsync<T>(endpoint, req, url =>
            {
                if (extraParams != null)
                {
                    url = extraParams(url);
                }
                return url;
            });
        }
        protected (bool ok, HttpResponseMessage? response) HandleResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }
    }
}
