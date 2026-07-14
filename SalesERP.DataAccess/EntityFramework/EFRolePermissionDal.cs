using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFRolePermissionDal : IRolePermissionDal
    {
        private readonly SalesERPContext _context;

        public EFRolePermissionDal(
            SalesERPContext context)
        {
            _context = context;
        }

        public async Task<List<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions
                .AsNoTracking()
                .OrderBy(x => x.GroupName)
                .ThenBy(x => x.DisplayName)
                .ToListAsync();
        }

        public async Task<List<int>> GetPermissionIdsByRoleIdAsync(int roleId)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Where(x => x.RoleId == roleId)
                .Select(x => x.PermissionId)
                .ToListAsync();
        }

        public async Task<bool> PermissionsExistAsync(List<int> permissionIds)
        {
            var uniqueIds = permissionIds.Distinct().ToList();

            var existingCount =
                await _context.Permissions.CountAsync(x =>
                    uniqueIds.Contains(x.PermissionId));

            return existingCount == uniqueIds.Count;
        }

        public async Task ReplaceRolePermissionsAsync(int roleId, List<int> permissionIds)
        {
            var uniquePermissionIds = permissionIds.Distinct().ToList();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var currentPermissions =
                await _context.RolePermissions
                    .Where(x => x.RoleId == roleId)
                    .ToListAsync();

            _context.RolePermissions.RemoveRange(currentPermissions);

            var newRolePermissions =
                uniquePermissionIds.Select(permissionId =>
                    new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permissionId
                    });

            await _context.RolePermissions.AddRangeAsync(newRolePermissions);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
    }
}