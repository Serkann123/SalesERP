using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public abstract class BaseCrudService<TResultDto, TCreateDto, TUpdateDto>
        : BaseService, IBaseCrudService<TResultDto, TCreateDto, TUpdateDto>
        where TResultDto : class
    {
        protected readonly string _controllerName;

        protected BaseCrudService(IHttpClientFactory httpClientFactory, string controllerName)
            : base(httpClientFactory)
        {
            _controllerName = controllerName;
        }

        public virtual Task<IPagedList<TResultDto>> GetAllAsync(GridifyRequest request)
        {
            return GetPagedListAsync<TResultDto>(_controllerName, request);
        }

        public virtual async Task<List<TResultDto>> GetAllAsync()
        {
            var request = new GridifyRequest { Page = 1, PageSize = 100 };
            var result = await GetPagedListAsync<TResultDto>(_controllerName, request);
            return result.ToList();
        }

        public virtual Task<TUpdateDto?> GetByIdAsync(int id)
        {
            return _httpClient.GetFromJsonAsync<TUpdateDto>($"{_controllerName}/{id}");
        }

        public virtual async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(TCreateDto createDto)
        {
            var response = await _httpClient.PostAsJsonAsync(_controllerName, createDto);
            return response.IsSuccessStatusCode ? (true, null) : (false, response);
        }

        public virtual async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(TUpdateDto updateDto)
        {
            var response = await _httpClient.PutAsJsonAsync(_controllerName, updateDto);
            return response.IsSuccessStatusCode ? (true, null) : (false, response);
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_controllerName}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}