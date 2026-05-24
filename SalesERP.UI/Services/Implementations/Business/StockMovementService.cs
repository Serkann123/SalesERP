using SalesERP.UI.Dtos.StockMovementDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class StockMovementService : IStockMovementService
    {
        private readonly HttpClient _httpClient;

        public StockMovementService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateStockMovementDto createStockMovementDto)
        {
            var response = await _httpClient.PostAsJsonAsync("StockMovement", createStockMovementDto);
            return response.IsSuccessStatusCode;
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

        public async Task<bool> UpdateAsync(UpdateStockMovementDto updateStockMovementDto)
        {
            var response = await _httpClient.PutAsJsonAsync("StockMovement", updateStockMovementDto);
            return response.IsSuccessStatusCode;
        }
    }
}
