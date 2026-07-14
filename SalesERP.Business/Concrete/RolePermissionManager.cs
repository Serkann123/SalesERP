using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class RolePermissionManager : IRolePermissionService
    {
        private readonly IRolePermissionDal _rolePermissionDal;

        public RolePermissionManager(IRolePermissionDal rolePermissionDal)
        {
            _rolePermissionDal = rolePermissionDal;
        }

        public async Task<List<Permission>> TGetAllPermissionsAsync()
        {
            return await _rolePermissionDal.GetAllPermissionsAsync();
        }

        public async Task<List<int>> TGetPermissionIdsByRoleIdAsync(int roleId)
        {
            return await _rolePermissionDal.GetPermissionIdsByRoleIdAsync(roleId);
        }

        public async Task<bool>
            TUpdateRolePermissionsAsync(int roleId, List<int> permissionIds)
        {
            permissionIds ??= new List<int>();

            var uniquePermissionIds = permissionIds
                .Distinct()
                .ToList();

            var permissionsExist =
                await _rolePermissionDal.PermissionsExistAsync(uniquePermissionIds);

            if (!permissionsExist)
                return false;

            await _rolePermissionDal
                .ReplaceRolePermissionsAsync(roleId, uniquePermissionIds);

            return true;
        }
    }
}