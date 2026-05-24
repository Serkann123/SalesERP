using SalesERP.UI.Dtos.InvoiceDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InvoiceService : IInvoiceService
    {
        private readonly HttpClient _httpClient;

        public InvoiceService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateInvoiceDto createInvoiceDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Invoice", createInvoiceDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Invoice/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultInvoiceDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultInvoiceDto>>("Invoice")
                ?? new List<ResultInvoiceDto>();
        }

        public async Task<UpdateInvoiceDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateInvoiceDto>($"Invoice/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateInvoiceDto updateInvoiceDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Invoice", updateInvoiceDto);
            return response.IsSuccessStatusCode;
        }
    }
}
