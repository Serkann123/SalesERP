using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateProductDto createProductDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Product", createProductDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Product/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultProductDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultProductDto>>("Product")
                ?? new List<ResultProductDto>();
        }

        public async Task<UpdateProductDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateProductDto>($"Product/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateProductDto updateProductDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Product", updateProductDto);
            return response.IsSuccessStatusCode;
        }
    }
}
