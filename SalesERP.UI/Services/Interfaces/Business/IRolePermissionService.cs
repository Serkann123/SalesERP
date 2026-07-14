using SalesERP.UI.Dtos.PermissionDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IRolePermissionService
    {
        Task<ResultRolePermissionDto?> GetByRoleIdAsync(int roleId);
        Task<(bool ok, HttpResponseMessage response)> UpdateAsync(
            int roleId, UpdateRolePermissionDto dto);
    }
}