using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Business.Concrete;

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

    public async Task<bool> TUpdateRolePermissionsAsync(int roleId, List<int> permissionIds)
    {
        permissionIds ??= [];

        var allPermissions = await _rolePermissionDal.GetAllPermissionsAsync();
        var permissionById = allPermissions.ToDictionary(x => x.PermissionId, x => x.Name);
        var permissionByName = allPermissions.ToDictionary(x => x.Name, x => x.PermissionId,
            StringComparer.OrdinalIgnoreCase);
        var selectedIds = permissionIds.Distinct().ToHashSet();

        if (selectedIds.Any(id => !permissionById.ContainsKey(id)))
            return false;

        var selectedNames = selectedIds.Select(id => permissionById[id]).
            ToHashSet(StringComparer.OrdinalIgnoreCase);

        AddFieldSalesPermissions(selectedIds, selectedNames, permissionByName);
        AddRequiredReadPermissions(selectedIds, selectedNames, permissionByName);

        await _rolePermissionDal.ReplaceRolePermissionsAsync(roleId, selectedIds.ToList());
        return true;
    }

    private static void AddFieldSalesPermissions(HashSet<int> selectedIds, 
        HashSet<string> selectedNames, IReadOnlyDictionary<string, int> permissionByName)
    {
        if (!selectedNames.Contains(AppPermissions.FieldSales.Access))
            return;

        var requiredPermissions = new[]
        {
            AppPermissions.Category.Read,
            AppPermissions.Product.Read,
            AppPermissions.Customer.Read,
            AppPermissions.Order.Read,
            AppPermissions.Order.Create,
            AppPermissions.OrderDetail.Read,
            AppPermissions.OrderDetail.Create
        };

        foreach (var permissionName in requiredPermissions)
        {
            if (permissionByName.TryGetValue(permissionName, out var permissionId))
            {
                selectedIds.Add(permissionId);
                selectedNames.Add(permissionName);
            }
        }
    }

    private static void AddRequiredReadPermissions(HashSet<int> selectedIds,
        HashSet<string> selectedNames, IReadOnlyDictionary<string, int> permissionByName)
    {
        var operationSuffixes = new[] { ".Create", ".Update", ".Delete" };

        var requiredReadNames = selectedNames
            .Where(name => operationSuffixes.Any(suffix => name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)))
            .Select(name => $"{name[..name.LastIndexOf('.')]}.Read")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var readName in requiredReadNames)
        {
            if (permissionByName.TryGetValue(readName, out var permissionId))
            {
                selectedIds.Add(permissionId);
                selectedNames.Add(readName);
            }
        }
    }
}