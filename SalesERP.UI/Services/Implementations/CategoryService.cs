using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public CategoryService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Category", createCategoryDto);
            return response.IsSuccessStatusCode;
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

        public async Task<bool> UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Category", updateCategoryDto);
            return response.IsSuccessStatusCode;
        }
    }
}