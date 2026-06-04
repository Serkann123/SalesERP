using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderDetailService : BaseFilterService<ResultOrderDetailDto>, IOrderDetailService
    {
        public OrderDetailService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "OrderDetail")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateOrderDetailDto createOrderDetailDto)
        {
            var response = await _httpClient.PostAsJsonAsync("OrderDetail", createOrderDetailDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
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

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateOrderDetailDto updateOrderDetailDto)
        {
            var response = await _httpClient.PutAsJsonAsync("OrderDetail", updateOrderDetailDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }
    }
}
