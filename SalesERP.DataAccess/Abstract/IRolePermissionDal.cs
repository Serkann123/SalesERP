using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface IRolePermissionDal
    {
        Task<List<Permission>> GetAllPermissionsAsync();

        Task<List<int>> GetPermissionIdsByRoleIdAsync(int roleId);

        Task<bool> PermissionsExistAsync(List<int> permissionIds);

        Task ReplaceRolePermissionsAsync(int roleId, List<int> permissionIds);
    }
}