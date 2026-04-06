using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly HttpClient _httpClient;

        public RoleService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateRoleDto createRoleDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Role", createRoleDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Role/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultRoleDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultRoleDto>>("Role")
                ?? new List<ResultRoleDto>();
        }

        public async Task<UpdateRoleDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateRoleDto>($"Role/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateRoleDto updateRoleDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Role", updateRoleDto);
            return response.IsSuccessStatusCode;
        }
    }
}
