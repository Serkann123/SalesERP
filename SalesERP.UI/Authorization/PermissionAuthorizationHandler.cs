using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.UI.Authorization
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly SalesERPContext _context;

        public PermissionAuthorizationHandler(
            SalesERPContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var userIdValue = context.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
                return;

            var hasPermission = await (
                from userRole in _context.UserRoles
                join rolePermission in _context.RolePermissions
                    on userRole.RoleId equals rolePermission.RoleId
                join permission in _context.Permissions
                    on rolePermission.PermissionId
                    equals permission.PermissionId
                where userRole.UserId == userId
                      && permission.Name
                      == requirement.PermissionName
                select permission.PermissionId
            ).AnyAsync();

            if (hasPermission)
                context.Succeed(requirement);
        }
    }
}