using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.DataAccess.Authorization;

public class EfPermissionChecker : IPermissionChecker
{
    private readonly SalesERPContext _context;

    public EfPermissionChecker(SalesERPContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPermissionAsync(int userId, string permissionName)
    {
        return await (
            from userRole in _context.UserRoles
            join rolePermission in _context.RolePermissions on userRole.RoleId 
            equals rolePermission.RoleId
            join permission in _context.Permissions on rolePermission.PermissionId
            equals permission.PermissionId
            where userRole.UserId == userId && permission.Name == permissionName
            select permission.PermissionId
        ).AnyAsync();
    }
}