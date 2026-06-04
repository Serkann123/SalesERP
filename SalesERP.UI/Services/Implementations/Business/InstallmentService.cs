using SalesERP.UI.Dtos.InstallmentDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InstallmentService : BaseFilterService<ResultInstallmentDto>, IInstallmentService
    {
        public InstallmentService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "Installment")
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateInstallmentDto createInstallmentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Installment", createInstallmentDto);
            return HandleResponse(response);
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

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateInstallmentDto updateInstallmentDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Installment", updateInstallmentDto);
            return HandleResponse(response);
        }
    }
}
