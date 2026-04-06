using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly HttpClient _httpClient;

        public CustomerService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateCustomerDto createCustomerDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Customer", createCustomerDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Customer/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultCustomerDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultCustomerDto>>("Customer")
                ?? new List<ResultCustomerDto>();
        }

        public async Task<UpdateCustomerDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateCustomerDto>($"Customer/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateCustomerDto updateCustomerDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Customer", updateCustomerDto);
            return response.IsSuccessStatusCode;
        }
    }
}
