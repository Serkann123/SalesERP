using SalesERP.UI.Dtos.InvoiceDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InvoiceService : BaseFilterService<ResultInvoiceDto>, IInvoiceService
    {
        public InvoiceService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "Invoice")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateInvoiceDto createInvoiceDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Invoice", createInvoiceDto);
            return HandleResponse(response);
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

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateInvoiceDto updateInvoiceDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Invoice", updateInvoiceDto);
            return HandleResponse(response);
        }
    }
}
