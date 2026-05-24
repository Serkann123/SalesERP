using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderService : IOrderService
    {
        private readonly HttpClient _httpClient;

        public OrderService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateOrderDto createOrderDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Order", createOrderDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Order/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultOrderDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultOrderDto>>("Order")
                ?? new List<ResultOrderDto>();
        }

        public async Task<UpdateOrderDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateOrderDto>($"Order/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateOrderDto updateOrderDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Order", updateOrderDto);
            return response.IsSuccessStatusCode;
        }
    }
}
