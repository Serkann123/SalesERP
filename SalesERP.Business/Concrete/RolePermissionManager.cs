using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Business.Concrete;

public class RolePermissionManager : IRolePermissionService
{
    private static readonly string[] OperationSuffixes =
    {
        ".Create",
        ".Update",
        ".Delete"
    };

    private readonly IRolePermissionDal _rolePermissionDal;

    public RolePermissionManager(
        IRolePermissionDal rolePermissionDal)
    {
        _rolePermissionDal = rolePermissionDal;
    }

    public async Task<List<Permission>>
        TGetAllPermissionsAsync()
    {
        return await _rolePermissionDal
            .GetAllPermissionsAsync();
    }

    public async Task<List<int>>
        TGetPermissionIdsByRoleIdAsync(int roleId)
    {
        return await _rolePermissionDal
            .GetPermissionIdsByRoleIdAsync(roleId);
    }

    public async Task<bool>
        TUpdateRolePermissionsAsync(
            int roleId,
            List<int> permissionIds)
    {
        permissionIds ??= [];

        var allPermissions =
            await _rolePermissionDal
                .GetAllPermissionsAsync();

        var permissionById =
            allPermissions.ToDictionary(
                permission => permission.PermissionId,
                permission => permission.Name);

        var permissionByName =
            allPermissions.ToDictionary(
                permission => permission.Name,
                permission => permission.PermissionId,
                StringComparer.OrdinalIgnoreCase);

        var selectedIds =
            permissionIds
                .Distinct()
                .ToHashSet();

        // İstemciden bilinmeyen permission ID geldiyse
        // işlemi kabul etme.
        if (selectedIds.Any(
                id => !permissionById.ContainsKey(id)))
        {
            return false;
        }

        var selectedNames =
            selectedIds
                .Select(id => permissionById[id])
                .ToHashSet(
                    StringComparer.OrdinalIgnoreCase);

        /*
         * Gizli permission checkboxları HTML değiştirilerek
         * gönderilmiş olabilir.
         *
         * Önce istemciden gelen bütün gizli permissionları
         * temizliyoruz. Gerekenler aşağıda yalnızca backend
         * kuralları tarafından tekrar eklenecek.
         */
        RemoveHiddenClientPermissions(
            selectedIds,
            selectedNames,
            permissionById);

        /*
         * FieldSales.Access seçilmişse gerekli bütün teknik
         * permissionlar backend tarafından eklenir.
         */
        AddFieldSalesPermissions(
            selectedIds,
            selectedNames,
            permissionByName);

        /*
         * Normal Admin işlemlerinde Create, Update veya Delete
         * yetkisi varsa ilgili Read yetkisi de eklenir.
         */
        AddRequiredReadPermissions(
            selectedIds,
            selectedNames,
            permissionByName);

        await _rolePermissionDal
            .ReplaceRolePermissionsAsync(
                roleId,
                selectedIds
                    .OrderBy(id => id)
                    .ToList());

        return true;
    }

    private static void RemoveHiddenClientPermissions(
        HashSet<int> selectedIds,
        HashSet<string> selectedNames,
        IReadOnlyDictionary<int, string> permissionById)
    {
        var hiddenIds =
            selectedIds
                .Where(id =>
                    permissionById.TryGetValue(
                        id,
                        out var permissionName) &&
                    PermissionManagementRules
                        .IsHidden(permissionName))
                .ToList();

        foreach (var hiddenId in hiddenIds)
        {
            if (permissionById.TryGetValue(
                    hiddenId,
                    out var permissionName))
            {
                selectedNames.Remove(permissionName);
            }

            selectedIds.Remove(hiddenId);
        }
    }

    private static void AddFieldSalesPermissions(
        HashSet<int> selectedIds,
        HashSet<string> selectedNames,
        IReadOnlyDictionary<string, int> permissionByName)
    {
        if (!selectedNames.Contains(
                AppPermissions.FieldSales.Access))
        {
            return;
        }

        AddPermissions(
            PermissionManagementRules
                .FieldSalesRequiredPermissions,
            selectedIds,
            selectedNames,
            permissionByName);
    }

    private static void AddRequiredReadPermissions(
        HashSet<int> selectedIds,
        HashSet<string> selectedNames,
        IReadOnlyDictionary<string, int> permissionByName)
    {
        var requiredReadPermissionNames =
            selectedNames
                .Where(RequiresReadPermission)
                .Select(GetReadPermissionName)
                .Where(name =>
                    !string.IsNullOrWhiteSpace(name))
                .Distinct(
                    StringComparer.OrdinalIgnoreCase)
                .ToList();

        AddPermissions(
            requiredReadPermissionNames!,
            selectedIds,
            selectedNames,
            permissionByName);
    }

    private static bool RequiresReadPermission(
        string permissionName)
    {
        /*
         * Order.Create Admin listeleme sayfasından açılmıyor.
         * FieldSales sepeti üzerinden kullanıldığı için
         * Order.Read zorunluluğu bulunmuyor.
         */
        if (string.Equals(
                permissionName,
                AppPermissions.Order.Create,
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        /*
         * OrderDetail.Create de kullanıcı tarafından ayrı bir
         * Admin sayfasından çalıştırılmıyor. Sipariş işleminin
         * teknik parçasıdır.
         */
        if (string.Equals(
                permissionName,
                AppPermissions.OrderDetail.Create,
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return OperationSuffixes.Any(
            suffix => permissionName.EndsWith(
                suffix,
                StringComparison.OrdinalIgnoreCase));
    }

    private static string? GetReadPermissionName(
        string permissionName)
    {
        var separatorIndex =
            permissionName.LastIndexOf('.');

        if (separatorIndex <= 0)
            return null;

        return
            $"{permissionName[..separatorIndex]}.Read";
    }

    private static void AddPermissions(
        IEnumerable<string> permissionNames,
        HashSet<int> selectedIds,
        HashSet<string> selectedNames,
        IReadOnlyDictionary<string, int> permissionByName)
    {
        foreach (var permissionName in permissionNames)
        {
            if (!permissionByName.TryGetValue(
                    permissionName,
                    out var permissionId))
            {
                continue;
            }

            selectedIds.Add(permissionId);
            selectedNames.Add(permissionName);
        }
    }
}