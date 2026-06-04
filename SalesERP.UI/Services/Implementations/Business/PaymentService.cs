using SalesERP.UI.Dtos.PaymentDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class PaymentService : BaseFilterService<ResultPaymentDto>, IPaymentService
    {
        public PaymentService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "Payment")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreatePaymentDto createPaymentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Payment", createPaymentDto);
            return HandleResponse(response);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Payment/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultPaymentDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultPaymentDto>>("Payment")
                ?? new List<ResultPaymentDto>();
        }

        public async Task<UpdatePaymentDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdatePaymentDto>($"Payment/{id}");
        }

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdatePaymentDto updatePaymentDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Payment", updatePaymentDto);
            return HandleResponse(response);
        }
    }
}
