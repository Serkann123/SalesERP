using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace SalesERP.UI.Extensions;
public static class IdentityExtensions
{
    public static void AddToModelState<T>(this IdentityResult result, ModelStateDictionary modelState)
    {
        var properties = typeof(T).GetProperties().Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var error in result.Errors)
        {
            var key = ResolveProperty(error.Code, properties);
            modelState.AddModelError(key, error.Description);
        }
    }
    private static string ResolveProperty(
    string? errorCode,
    HashSet<string> properties)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
            return string.Empty;

        if (errorCode.Equals(
                "ProtectedRoleStatus",
                StringComparison.OrdinalIgnoreCase) ||
            errorCode.Equals(
                "RoleAssignedToUser",
                StringComparison.OrdinalIgnoreCase))
        {
            return FindProperty(properties, "Status");
        }

        if (errorCode.Contains(
                "UserName",
                StringComparison.OrdinalIgnoreCase))
        {
            return FindProperty(properties, "UserName");
        }

        if (errorCode.Contains(
                "Email",
                StringComparison.OrdinalIgnoreCase))
        {
            return FindProperty(properties, "Email");
        }

        if (errorCode.Contains(
                "Password",
                StringComparison.OrdinalIgnoreCase))
        {
            return FindProperty(properties, "Password");
        }

        if (errorCode.Contains(
                "Role",
                StringComparison.OrdinalIgnoreCase))
        {
            var roleName =
                FindProperty(properties, "RoleName");

            return string.IsNullOrEmpty(roleName)
                ? FindProperty(properties, "Name")
                : roleName;
        }

        return string.Empty;
    }
    private static string FindProperty(HashSet<string> properties, string propertyName)
    {
        return properties.Contains(propertyName) ? propertyName : string.Empty;
    }
}