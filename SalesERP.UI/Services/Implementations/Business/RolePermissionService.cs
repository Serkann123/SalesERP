using SalesERP.UI.Dtos.PermissionDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class RolePermissionService : BaseService, IRolePermissionService
    {
        public RolePermissionService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        public async Task<ResultRolePermissionDto?> GetByRoleIdAsync(int roleId)
        {
            var response = await _httpClient.GetAsync($"RolePermission/{roleId}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ResultRolePermissionDto>();
        }

        public async Task<(bool ok, HttpResponseMessage response)> UpdateAsync
            (int roleId, UpdateRolePermissionDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"RolePermission/{roleId}",
                dto);

            return (response.IsSuccessStatusCode, response);
        }
    }
}