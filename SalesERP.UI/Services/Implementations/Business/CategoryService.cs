using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CategoryService : BaseFilterService<ResultCategoryDto>, ICategoryService
    {
        public CategoryService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "Category")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Category", createCategoryDto);
            return HandleResponse(response);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Category/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultCategoryDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultCategoryDto>>("Category")
                ?? new List<ResultCategoryDto>();
        }

        public async Task<UpdateCategoryDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateCategoryDto>($"Category/{id}");
        }

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Category", updateCategoryDto);
            return HandleResponse(response);
        }
    }
}