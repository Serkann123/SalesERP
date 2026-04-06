using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SalesERPAPI");
        }

        public async Task<bool> CreateAsync(CreateUserDto createUserDto)
        {
            var response = await _httpClient.PostAsJsonAsync("User", createUserDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"User/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultUserDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultUserDto>>("User")
                ?? new List<ResultUserDto>();
        }

        public async Task<UpdateUserDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateUserDto>($"User/{id}");
        }

        public async Task<bool> UpdateAsync(UpdateUserDto updateUserDto)
        {
            var response = await _httpClient.PutAsJsonAsync("User", updateUserDto);
            return response.IsSuccessStatusCode;
        }
    }
}
