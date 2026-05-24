using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductEntryService : IProductEntryService
    {
        private readonly HttpClient _httpClient;

        public ProductEntryService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateProductEntryDto createProductEntryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("ProductEntry", createProductEntryDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"ProductEntry/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultProductEntryDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultProductEntryDto>>("ProductEntry")
                ?? new List<ResultProductEntryDto>();
        }

        public async Task<UpdateProductEntryDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateProductEntryDto>($"ProductEntry/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateProductEntryDto updateProductEntryDto)
        {
            var response = await _httpClient.PutAsJsonAsync("ProductEntry", updateProductEntryDto);
            return response.IsSuccessStatusCode;
        }
    }
}
