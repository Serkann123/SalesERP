using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.DataAccess.Authorization;

public sealed class EfPermissionChecker : IPermissionChecker
{
    private readonly SalesERPContext _context;

    public EfPermissionChecker(SalesERPContext context)
    {
        _context = context;
    }

    public Task<bool> HasPermissionAsync(int userId, string permissionName)
    {
        return (
            from user in _context.Users.AsNoTracking()
            join userRole in _context.UserRoles
                on user.Id equals userRole.UserId
            join role in _context.Roles.AsNoTracking()
                on userRole.RoleId equals role.Id
            join rolePermission in _context.RolePermissions
                on role.Id equals rolePermission.RoleId
            join permission in _context.Permissions
                on rolePermission.PermissionId
                equals permission.PermissionId
            where user.Id == userId
                  && user.Status
                  && role.Status
                  && permission.Name == permissionName
            select permission.PermissionId
        ).AnyAsync();
    }
}