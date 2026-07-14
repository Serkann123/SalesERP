using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface IRolePermissionService
    {
        Task<List<Permission>> TGetAllPermissionsAsync();

        Task<List<int>> TGetPermissionIdsByRoleIdAsync(int roleId);

        Task<bool> TUpdateRolePermissionsAsync(int roleId, List<int> permissionIds);
    }
}