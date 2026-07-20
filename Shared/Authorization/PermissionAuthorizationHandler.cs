using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SalesERP.Shared.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionChecker _permissionChecker;

    public PermissionAuthorizationHandler(IPermissionChecker permissionChecker)
    {
        _permissionChecker = permissionChecker;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
      PermissionRequirement requirement)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        var userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return;

        var hasPermission = await _permissionChecker.HasPermissionAsync(
                    userId,
                    requirement.PermissionName);

        if (hasPermission)
            context.Succeed(requirement);
    }
}