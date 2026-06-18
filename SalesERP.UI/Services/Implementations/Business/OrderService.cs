using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderService : BaseFilterService<ResultOrderWithCustomerDto>, IOrderService
    {
        public OrderService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "Order")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateOrderDto createOrderDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Order", createOrderDto);
            return HandleResponse(response);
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

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateOrderDto updateOrderDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Order", updateOrderDto);
            return HandleResponse(response);
        }
    }
}
