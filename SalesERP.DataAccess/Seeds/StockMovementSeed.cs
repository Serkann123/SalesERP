using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class StockMovementSeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StockMovement>().HasData(
           new { StockMovementId = 1, ProductId = 1, MovementType = "In", Quantity = 93, Date = new DateTime(2025, 1, 9, 9, 0, 0, DateTimeKind.Utc), Description = "Marmara Gross Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 2, ProductId = 2, MovementType = "In", Quantity = 106, Date = new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc), Description = "Ege Lojistik Gıda giriş irsaliyesi", Status = true },
           new { StockMovementId = 3, ProductId = 22, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 2, 25, 16, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 4, ProductId = 4, MovementType = "In", Quantity = 132, Date = new DateTime(2025, 1, 27, 12, 0, 0, DateTimeKind.Utc), Description = "Karadeniz Toptan giriş irsaliyesi", Status = true },
           new { StockMovementId = 5, ProductId = 5, MovementType = "In", Quantity = 145, Date = new DateTime(2025, 2, 2, 13, 0, 0, DateTimeKind.Utc), Description = "Başkent Kırtasiye giriş irsaliyesi", Status = true },
           new { StockMovementId = 6, ProductId = 43, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 3, 21, 14, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 7, ProductId = 7, MovementType = "In", Quantity = 171, Date = new DateTime(2025, 2, 14, 9, 0, 0, DateTimeKind.Utc), Description = "OfisNet Tedarik giriş irsaliyesi", Status = true },
           new { StockMovementId = 8, ProductId = 8, MovementType = "In", Quantity = 184, Date = new DateTime(2025, 2, 20, 10, 0, 0, DateTimeKind.Utc), Description = "Doğa Pet Ürünleri giriş irsaliyesi", Status = true },
           new { StockMovementId = 9, ProductId = 14, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 4, 14, 17, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 10, ProductId = 10, MovementType = "In", Quantity = 210, Date = new DateTime(2025, 3, 4, 12, 0, 0, DateTimeKind.Utc), Description = "Anadolu Tedarik A.Ş. giriş irsaliyesi", Status = true },
           new { StockMovementId = 11, ProductId = 11, MovementType = "In", Quantity = 223, Date = new DateTime(2025, 3, 10, 13, 0, 0, DateTimeKind.Utc), Description = "Marmara Gross Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 12, ProductId = 35, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 5, 8, 15, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 13, ProductId = 13, MovementType = "In", Quantity = 249, Date = new DateTime(2025, 3, 22, 9, 0, 0, DateTimeKind.Utc), Description = "Akdeniz Sarf Deposu giriş irsaliyesi", Status = true },
           new { StockMovementId = 14, ProductId = 14, MovementType = "In", Quantity = 262, Date = new DateTime(2025, 3, 28, 10, 0, 0, DateTimeKind.Utc), Description = "Karadeniz Toptan giriş irsaliyesi", Status = true },
           new { StockMovementId = 15, ProductId = 6, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 6, 1, 13, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 16, ProductId = 16, MovementType = "In", Quantity = 288, Date = new DateTime(2025, 4, 9, 12, 0, 0, DateTimeKind.Utc), Description = "Hijyen Plus giriş irsaliyesi", Status = true },
           new { StockMovementId = 17, ProductId = 17, MovementType = "In", Quantity = 81, Date = new DateTime(2025, 4, 15, 13, 0, 0, DateTimeKind.Utc), Description = "OfisNet Tedarik giriş irsaliyesi", Status = true },
           new { StockMovementId = 18, ProductId = 27, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 6, 25, 16, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 19, ProductId = 19, MovementType = "In", Quantity = 107, Date = new DateTime(2025, 4, 27, 9, 0, 0, DateTimeKind.Utc), Description = "Mega Market Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 20, ProductId = 20, MovementType = "In", Quantity = 120, Date = new DateTime(2025, 5, 3, 10, 0, 0, DateTimeKind.Utc), Description = "Anadolu Tedarik A.Ş. giriş irsaliyesi", Status = true },
           new { StockMovementId = 21, ProductId = 48, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 7, 19, 14, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 22, ProductId = 22, MovementType = "In", Quantity = 146, Date = new DateTime(2025, 5, 15, 12, 0, 0, DateTimeKind.Utc), Description = "Ege Lojistik Gıda giriş irsaliyesi", Status = true },
           new { StockMovementId = 23, ProductId = 23, MovementType = "In", Quantity = 159, Date = new DateTime(2025, 5, 21, 13, 0, 0, DateTimeKind.Utc), Description = "Akdeniz Sarf Deposu giriş irsaliyesi", Status = true },
           new { StockMovementId = 24, ProductId = 19, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 8, 12, 17, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 25, ProductId = 25, MovementType = "In", Quantity = 185, Date = new DateTime(2025, 6, 2, 9, 0, 0, DateTimeKind.Utc), Description = "Başkent Kırtasiye giriş irsaliyesi", Status = true },
           new { StockMovementId = 26, ProductId = 26, MovementType = "In", Quantity = 198, Date = new DateTime(2025, 6, 8, 10, 0, 0, DateTimeKind.Utc), Description = "Hijyen Plus giriş irsaliyesi", Status = true },
           new { StockMovementId = 27, ProductId = 40, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 9, 5, 15, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 28, ProductId = 28, MovementType = "In", Quantity = 224, Date = new DateTime(2025, 6, 20, 12, 0, 0, DateTimeKind.Utc), Description = "Doğa Pet Ürünleri giriş irsaliyesi", Status = true },
           new { StockMovementId = 29, ProductId = 29, MovementType = "In", Quantity = 237, Date = new DateTime(2025, 6, 26, 13, 0, 0, DateTimeKind.Utc), Description = "Mega Market Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 30, ProductId = 11, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 9, 29, 13, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 31, ProductId = 31, MovementType = "In", Quantity = 263, Date = new DateTime(2025, 7, 8, 9, 0, 0, DateTimeKind.Utc), Description = "Marmara Gross Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 32, ProductId = 32, MovementType = "In", Quantity = 276, Date = new DateTime(2025, 7, 14, 10, 0, 0, DateTimeKind.Utc), Description = "Ege Lojistik Gıda giriş irsaliyesi", Status = true },
           new { StockMovementId = 33, ProductId = 32, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 10, 23, 16, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 34, ProductId = 34, MovementType = "In", Quantity = 82, Date = new DateTime(2025, 7, 26, 12, 0, 0, DateTimeKind.Utc), Description = "Karadeniz Toptan giriş irsaliyesi", Status = true },
           new { StockMovementId = 35, ProductId = 35, MovementType = "In", Quantity = 95, Date = new DateTime(2025, 8, 1, 13, 0, 0, DateTimeKind.Utc), Description = "Başkent Kırtasiye giriş irsaliyesi", Status = true },
           new { StockMovementId = 36, ProductId = 3, MovementType = "Out", Quantity = 5, Date = new DateTime(2025, 11, 16, 14, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 37, ProductId = 37, MovementType = "In", Quantity = 121, Date = new DateTime(2025, 8, 13, 9, 0, 0, DateTimeKind.Utc), Description = "OfisNet Tedarik giriş irsaliyesi", Status = true },
           new { StockMovementId = 38, ProductId = 38, MovementType = "In", Quantity = 134, Date = new DateTime(2025, 8, 19, 10, 0, 0, DateTimeKind.Utc), Description = "Doğa Pet Ürünleri giriş irsaliyesi", Status = true },
           new { StockMovementId = 39, ProductId = 24, MovementType = "Out", Quantity = 12, Date = new DateTime(2025, 12, 10, 17, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 40, ProductId = 40, MovementType = "In", Quantity = 160, Date = new DateTime(2025, 8, 31, 12, 0, 0, DateTimeKind.Utc), Description = "Anadolu Tedarik A.Ş. giriş irsaliyesi", Status = true },
           new { StockMovementId = 41, ProductId = 41, MovementType = "In", Quantity = 173, Date = new DateTime(2025, 9, 6, 13, 0, 0, DateTimeKind.Utc), Description = "Marmara Gross Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 42, ProductId = 45, MovementType = "Out", Quantity = 5, Date = new DateTime(2026, 1, 3, 15, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 43, ProductId = 43, MovementType = "In", Quantity = 199, Date = new DateTime(2025, 9, 18, 9, 0, 0, DateTimeKind.Utc), Description = "Akdeniz Sarf Deposu giriş irsaliyesi", Status = true },
           new { StockMovementId = 44, ProductId = 44, MovementType = "In", Quantity = 212, Date = new DateTime(2025, 9, 24, 10, 0, 0, DateTimeKind.Utc), Description = "Karadeniz Toptan giriş irsaliyesi", Status = true },
           new { StockMovementId = 45, ProductId = 16, MovementType = "Out", Quantity = 12, Date = new DateTime(2026, 1, 27, 13, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 46, ProductId = 46, MovementType = "In", Quantity = 238, Date = new DateTime(2025, 10, 6, 12, 0, 0, DateTimeKind.Utc), Description = "Hijyen Plus giriş irsaliyesi", Status = true },
           new { StockMovementId = 47, ProductId = 47, MovementType = "In", Quantity = 251, Date = new DateTime(2025, 10, 12, 13, 0, 0, DateTimeKind.Utc), Description = "OfisNet Tedarik giriş irsaliyesi", Status = true },
           new { StockMovementId = 48, ProductId = 37, MovementType = "Out", Quantity = 5, Date = new DateTime(2026, 2, 20, 16, 0, 0, DateTimeKind.Utc), Description = "Sipariş sevkiyatına bağlı stok çıkışı", Status = true },
           new { StockMovementId = 49, ProductId = 49, MovementType = "In", Quantity = 277, Date = new DateTime(2025, 10, 24, 9, 0, 0, DateTimeKind.Utc), Description = "Mega Market Dağıtım giriş irsaliyesi", Status = true },
           new { StockMovementId = 50, ProductId = 50, MovementType = "In", Quantity = 290, Date = new DateTime(2025, 10, 30, 10, 0, 0, DateTimeKind.Utc), Description = "Anadolu Tedarik A.Ş. giriş irsaliyesi", Status = true }
       );
        }
    }
}