using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductEntryService : BaseFilterService<ResultProductEntryDto>, IProductEntryService
    {
        public ProductEntryService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "ProductEntry")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateProductEntryDto createProductEntryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("ProductEntry", createProductEntryDto);
            return HandleResponse(response);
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

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateProductEntryDto updateProductEntryDto)
        {
            var response = await _httpClient.PutAsJsonAsync("ProductEntry", updateProductEntryDto);
            return HandleResponse(response);
        }
    }
}
