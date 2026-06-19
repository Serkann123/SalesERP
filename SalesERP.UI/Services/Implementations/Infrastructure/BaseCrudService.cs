
namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public abstract class BaseCrudService<TResultDto, TCreateDto, TUpdateDto>
       : BaseFilterService<TResultDto>
        where TResultDto : class
    {
        protected readonly string _controllerName;

        protected BaseCrudService(IHttpClientFactory httpClientFactory, string controllerName)
            : base(httpClientFactory, controllerName)
        {
            _controllerName = controllerName;
        }

        public virtual async Task<List<TResultDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TResultDto>>(_controllerName)
                ?? new List<TResultDto>();
        }

        public virtual async Task<TUpdateDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<TUpdateDto>($"{_controllerName}/{id}");
        }

        public virtual async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(TCreateDto createDto)
        {
            var response = await _httpClient.PostAsJsonAsync(_controllerName, createDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }

        public virtual async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(TUpdateDto updateDto)
        {
            var response = await _httpClient.PutAsJsonAsync(_controllerName, updateDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_controllerName}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}