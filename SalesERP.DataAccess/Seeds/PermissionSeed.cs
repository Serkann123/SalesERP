using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.DataAccess.Seeds;

public class PermissionSeed : IEntitySeed
{
    public void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permission>().HasData(
            Create(1, AppPermissions.Category.Read, "Kategorileri Görüntüleme", "Kategori Yönetimi"),
            Create(2, AppPermissions.Category.Create, "Kategori Ekleme", "Kategori Yönetimi"),
            Create(3, AppPermissions.Category.Update, "Kategori Güncelleme", "Kategori Yönetimi"),
            Create(4, AppPermissions.Category.Delete, "Kategori Silme", "Kategori Yönetimi"),

            Create(5, AppPermissions.Product.Read, "Ürünleri Görüntüleme", "Ürün Yönetimi"),
            Create(6, AppPermissions.Product.Create, "Ürün Ekleme", "Ürün Yönetimi"),
            Create(7, AppPermissions.Product.Update, "Ürün Güncelleme", "Ürün Yönetimi"),
            Create(8, AppPermissions.Product.Delete, "Ürün Silme", "Ürün Yönetimi"),

            Create(9, AppPermissions.Customer.Read, "Müşterileri Görüntüleme", "Müşteri Yönetimi"),
            Create(10, AppPermissions.Customer.Create, "Müşteri Ekleme", "Müşteri Yönetimi"),
            Create(11, AppPermissions.Customer.Update, "Müşteri Güncelleme", "Müşteri Yönetimi"),
            Create(12, AppPermissions.Customer.Delete, "Müşteri Silme", "Müşteri Yönetimi"),

            Create(13, AppPermissions.Order.Read, "Siparişleri Görüntüleme", "Sipariş Yönetimi"),
            Create(14, AppPermissions.Order.Create, "Sipariş Oluşturma", "Sipariş Yönetimi"),
            Create(15, AppPermissions.Order.Update, "Sipariş Güncelleme", "Sipariş Yönetimi"),
            Create(16, AppPermissions.Order.Delete, "Sipariş Silme", "Sipariş Yönetimi"),

            Create(17, AppPermissions.Invoice.Read, "Faturaları Görüntüleme", "Finans Yönetimi"),
            Create(18, AppPermissions.Invoice.Create, "Fatura Oluşturma", "Finans Yönetimi"),
            Create(19, AppPermissions.Invoice.Update, "Fatura Güncelleme", "Finans Yönetimi"),
            Create(20, AppPermissions.Invoice.Delete, "Fatura Silme", "Finans Yönetimi"),

            Create(21, AppPermissions.Payment.Read, "Ödemeleri Görüntüleme", "Finans Yönetimi"),
            Create(22, AppPermissions.Payment.Create, "Ödeme Oluşturma", "Finans Yönetimi"),
            Create(23, AppPermissions.Payment.Update, "Ödeme Güncelleme", "Finans Yönetimi"),
            Create(24, AppPermissions.Payment.Delete, "Ödeme Silme", "Finans Yönetimi"),

            Create(25, AppPermissions.ProductEntry.Read, "Ürün Girişlerini Görüntüleme", "Stok Yönetimi"),
            Create(26, AppPermissions.ProductEntry.Create, "Ürün Girişi Oluşturma", "Stok Yönetimi"),
            Create(27, AppPermissions.ProductEntry.Update, "Ürün Girişi Güncelleme", "Stok Yönetimi"),
            Create(28, AppPermissions.ProductEntry.Delete, "Ürün Girişi Silme", "Stok Yönetimi"),

            Create(29, AppPermissions.StockMovement.Read, "Stok Hareketlerini Görüntüleme", "Stok Yönetimi"),
            Create(30, AppPermissions.StockMovement.Create, "Stok Hareketi Oluşturma", "Stok Yönetimi"),
            Create(31, AppPermissions.StockMovement.Update, "Stok Hareketi Güncelleme", "Stok Yönetimi"),
            Create(32, AppPermissions.StockMovement.Delete, "Stok Hareketi Silme", "Stok Yönetimi"),

            Create(33, AppPermissions.User.Read, "Kullanıcıları Görüntüleme", "Sistem Yönetimi"),
            Create(34, AppPermissions.User.Create, "Kullanıcı Oluşturma", "Sistem Yönetimi"),
            Create(35, AppPermissions.User.Update, "Kullanıcı Güncelleme", "Sistem Yönetimi"),
            Create(36, AppPermissions.User.Delete, "Kullanıcı Silme", "Sistem Yönetimi"),

            Create(37, AppPermissions.Role.Read, "Rolleri Görüntüleme", "Sistem Yönetimi"),
            Create(38, AppPermissions.Role.Create, "Rol Oluşturma", "Sistem Yönetimi"),
            Create(39, AppPermissions.Role.Update, "Rol Güncelleme", "Sistem Yönetimi"),
            Create(40, AppPermissions.Role.Delete, "Rol Silme", "Sistem Yönetimi"),
            Create(41, AppPermissions.Role.ManagePermissions, "Rol Yetkilerini Yönetme", "Sistem Yönetimi"),

            Create(42, AppPermissions.OrderDetail.Read, "Sipariş Detaylarını Görüntüleme", "Sipariş Detay Yönetimi"),
            Create(43, AppPermissions.OrderDetail.Create, "Sipariş Detayı Oluşturma", "Sipariş Detay Yönetimi"),
            Create(44, AppPermissions.OrderDetail.Update, "Sipariş Detayı Güncelleme", "Sipariş Detay Yönetimi"),
            Create(45, AppPermissions.OrderDetail.Delete, "Sipariş Detayı Silme", "Sipariş Detay Yönetimi"),

            Create(46, AppPermissions.Installment.Read, "Taksitleri Görüntüleme", "Finans Yönetimi"),
            Create(47, AppPermissions.Installment.Create, "Taksit Oluşturma", "Finans Yönetimi"),
            Create(48, AppPermissions.Installment.Update, "Taksit Güncelleme", "Finans Yönetimi"),
            Create(49, AppPermissions.Installment.Delete, "Taksit Silme", "Finans Yönetimi"),

            Create(50, AppPermissions.FieldSales.Access, "Saha Satış Ekranına Erişim", "Saha Satış Yönetimi"),
            Create(51, AppPermissions.Restore.Manage, "Pasif Kayıtları Yönetme", "Sistem Yönetimi")
        );
    }

    private static Permission Create(
        int id,
        string name,
        string displayName,
        string groupName)
    {
        return new Permission
        {
            PermissionId = id,
            Name = name,
            DisplayName = displayName,
            GroupName = groupName
        };
    }
}
