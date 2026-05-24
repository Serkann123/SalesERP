using SalesERP.UI.Dtos.PaymentDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;

        public PaymentService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreatePaymentDto createPaymentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Payment", createPaymentDto);
            return response.IsSuccessStatusCode;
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

        public async Task<bool> UpdateAsync(UpdatePaymentDto updatePaymentDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Payment", updatePaymentDto);
            return response.IsSuccessStatusCode;
        }
    }
}
