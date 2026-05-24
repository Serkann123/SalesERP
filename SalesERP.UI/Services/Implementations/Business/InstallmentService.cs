using SalesERP.UI.Dtos.InstallmentDto;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InstallmentService : IInstallmentService
    {
        private readonly HttpClient _httpClient;

        public InstallmentService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateInstallmentDto createInstallmentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Installment", createInstallmentDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Installment/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultInstallmentDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultInstallmentDto>>("Installment")
                ?? new List<ResultInstallmentDto>();
        }

        public async Task<UpdateInstallmentDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateInstallmentDto>($"Installment/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateInstallmentDto updateInstallmentDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Installment", updateInstallmentDto);
            return response.IsSuccessStatusCode;
        }
    }
}
