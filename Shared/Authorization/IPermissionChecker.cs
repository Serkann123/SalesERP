namespace SalesERP.Shared.Authorization;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(
        int userId,
        string permissionName);
}