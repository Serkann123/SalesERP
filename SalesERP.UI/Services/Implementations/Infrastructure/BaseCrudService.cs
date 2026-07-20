using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public abstract class BaseCrudService<TResultDto, TCreateDto, TUpdateDto> : BaseService, IBaseCrudService<TResultDto, TCreateDto, TUpdateDto>
        where TResultDto : class
    {
        protected readonly string _controllerName;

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

        public virtual Task<TUpdateDto?> GetByIdAsync(int id)
            => _httpClient.GetFromJsonAsync<TUpdateDto>($"{_controllerName}/{id}");

        public virtual Task<(bool ok, HttpResponseMessage? response)> CreateAsync(
            TCreateDto createDto)
            => ExecuteAsync(() => _httpClient.PostAsJsonAsync(_controllerName, createDto));

        public virtual Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(
            TUpdateDto updateDto)
            => ExecuteAsync(() => _httpClient.PutAsJsonAsync(_controllerName, updateDto));

        public virtual async Task<bool> DeleteAsync(int id)
            => (await _httpClient.DeleteAsync($"{_controllerName}/{id}")).IsSuccessStatusCode;

        protected async Task<(bool ok, HttpResponseMessage? response)> ExecuteAsync(
            Func<Task<HttpResponseMessage>> request)
        {
            var response = await request();
            return response.IsSuccessStatusCode ? (true, null) : (false, response);
        }
    }
}