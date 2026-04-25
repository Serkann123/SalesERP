using SalesERP.UI.Dtos.FilteredDto;
using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations
{
    public class BaseService
    {
        protected readonly HttpClient _httpClient;

        public BaseService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        protected async Task<IPagedList<T>> GetPagedListAsync<T>(string endpoint, BaseFilterRequest req)
        {
            var url = $"{endpoint}?Search={req.Search}&Page={req.Page}&PageSize={req.PageSize}";

            if (req.SearchFields != null)
            {
                foreach (var field in req.SearchFields)
                {
                    url += $"&SearchFields={field}";
                }
            }

            var response = await _httpClient.GetFromJsonAsync<ApiResponseDto<T>>(url);

            var data = response.Data ?? new List<T>();
            var totalCount = response.TotalCount;

            // StaticPagedList hazır bir class'tır.
            // API’den gelen sayfalanmış veriyi (data + totalCount) IPagedList tipine dönüştürür.
            return new StaticPagedList<T>(
                data,
                req.Page,
                req.PageSize,
                totalCount
            );
        }
    }
}
