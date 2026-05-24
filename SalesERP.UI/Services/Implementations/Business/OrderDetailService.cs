using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly HttpClient _httpClient;

        public OrderDetailService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateOrderDetailDto createOrderDetailDto)
        {
            var response = await _httpClient.PostAsJsonAsync("OrderDetail", createOrderDetailDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"OrderDetail/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultOrderDetailDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultOrderDetailDto>>("OrderDetail")
                ?? new List<ResultOrderDetailDto>();
        }

        public async Task<UpdateOrderDetailDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateOrderDetailDto>($"OrderDetail/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateOrderDetailDto updateOrderDetailDto)
        {
            var response = await _httpClient.PutAsJsonAsync("OrderDetail", updateOrderDetailDto);
            return response.IsSuccessStatusCode;
        }
    }
}
