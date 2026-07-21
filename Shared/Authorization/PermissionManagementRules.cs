namespace SalesERP.Shared.Authorization;

public static class PermissionManagementRules
{
    /// <summary>
    /// Admin panelinde doğrudan kullanıcı tarafından açılan
    /// bir sayfası bulunmayan teknik yetkilerdir.
    ///
    /// Bu yetkiler veritabanında kalır fakat rol yönetimi
    /// ekranında ayrı checkbox olarak gösterilmez.
    /// </summary>
    private static readonly HashSet<string>
        HiddenPermissions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                // Sipariş yalnızca FieldSales sepetinden oluşturulur.
                AppPermissions.Order.Create,

                // Sipariş detayları sipariş oluşturma işlemi
                // içerisinde sistem tarafından yönetilir.
                AppPermissions.OrderDetail.Create,
                AppPermissions.OrderDetail.Update,
                AppPermissions.OrderDetail.Delete,

                // Stok kabul kaydı oluşturulduktan sonra
                // değiştirilmez veya silinmez.
                AppPermissions.ProductEntry.Update,
                AppPermissions.ProductEntry.Delete,

                // Stok hareketleri kullanıcı tarafından
                // oluşturulmaz, değiştirilmez veya silinmez.
                AppPermissions.StockMovement.Create,
                AppPermissions.StockMovement.Update,
                AppPermissions.StockMovement.Delete
            };

    /// <summary>
    /// FieldSales ekranının çalışması için gereken teknik
    /// yetkilerdir. Kullanıcı yalnızca FieldSales.Access
    /// yetkisini seçer; bu yetkiler backend tarafından eklenir.
    /// </summary>
    public static readonly IReadOnlyCollection<string>
        FieldSalesRequiredPermissions =
            new[]
            {
                AppPermissions.Category.Read,
                AppPermissions.Product.Read,
                AppPermissions.Customer.Read,

                // FieldSales sipariş oluşturabilir.
                AppPermissions.Order.Create,

                // Mevcut sipariş oluşturma akışı sipariş
                // detaylarını ayrıca kullanıyorsa gereklidir.
                AppPermissions.OrderDetail.Create
            };

    /// <summary>
    /// Yetkinin rol yönetimi ekranında gösterilip
    /// gösterilmeyeceğini belirler.
    /// </summary>
    public static bool IsVisible(string permissionName)
    {
        if (string.IsNullOrWhiteSpace(permissionName))
            return false;

        return !HiddenPermissions.Contains(permissionName);
    }

    /// <summary>
    /// İstemciden gönderilen gizli yetkilerin doğrudan
    /// kabul edilmesini engellemek için kullanılır.
    /// </summary>
    public static bool IsHidden(string permissionName)
    {
        if (string.IsNullOrWhiteSpace(permissionName))
            return false;

        return HiddenPermissions.Contains(permissionName);
    }
}