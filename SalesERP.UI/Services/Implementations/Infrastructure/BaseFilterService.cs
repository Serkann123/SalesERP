using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class BaseFilterService<TDto> : BaseService, IFilteredService<TDto> where TDto : class
    {
        private readonly string _endpoint;

        public BaseFilterService(IHttpClientFactory httpClientFactory, string endpoint)
            : base(httpClientFactory)
        {
            _endpoint = endpoint;
        }

        public async Task<IPagedList<TDto>> GetFilteredAsync(BaseFilterRequest req)
        {
            return await GetPagedListAsync<TDto>($"{_endpoint}/Filter", req);
        }
    }
}
