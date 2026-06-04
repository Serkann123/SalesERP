using SalesERP.UI.Dtos.StockMovementDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class StockMovementService : BaseFilterService<ResultStockMovementDto>, IStockMovementService
    {
        public StockMovementService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, "StockMovement")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateStockMovementDto createStockMovementDto)
        {
            var response = await _httpClient.PostAsJsonAsync("StockMovement", createStockMovementDto);
            return HandleResponse(response);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"StockMovement/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultStockMovementDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultStockMovementDto>>("StockMovement")
                ?? new List<ResultStockMovementDto>();
        }

        public async Task<UpdateStockMovementDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateStockMovementDto>($"StockMovement/{id}");
        }

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateStockMovementDto updateStockMovementDto)
        {
            var response = await _httpClient.PutAsJsonAsync("StockMovement", updateStockMovementDto);
            return HandleResponse(response);
        }
    }
}
