using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class ProductEntrySeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductEntry>().HasData(
            new { ProductEntryId = 1, ProductId = 1, Quantity = 93, EntryDate = new DateTime(2025, 1, 9, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 136.73m, SupplierName = "Marmara Gross Dağıtım", Status = true },
            new { ProductEntryId = 2, ProductId = 2, Quantity = 106, EntryDate = new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 251.93m, SupplierName = "Ege Lojistik Gıda", Status = true },
            new { ProductEntryId = 3, ProductId = 3, Quantity = 119, EntryDate = new DateTime(2025, 1, 21, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 215.64m, SupplierName = "Akdeniz Sarf Deposu", Status = true },
            new { ProductEntryId = 4, ProductId = 4, Quantity = 132, EntryDate = new DateTime(2025, 1, 27, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 122.22m, SupplierName = "Karadeniz Toptan", Status = true },
            new { ProductEntryId = 5, ProductId = 5, Quantity = 145, EntryDate = new DateTime(2025, 2, 2, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 111.53m, SupplierName = "Başkent Kırtasiye", Status = true },
            new { ProductEntryId = 6, ProductId = 6, Quantity = 158, EntryDate = new DateTime(2025, 2, 8, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 100.73m, SupplierName = "Hijyen Plus", Status = true },
            new { ProductEntryId = 7, ProductId = 7, Quantity = 171, EntryDate = new DateTime(2025, 2, 14, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 161.93m, SupplierName = "OfisNet Tedarik", Status = true },
            new { ProductEntryId = 8, ProductId = 8, Quantity = 184, EntryDate = new DateTime(2025, 2, 20, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 64.73m, SupplierName = "Doğa Pet Ürünleri", Status = true },
            new { ProductEntryId = 9, ProductId = 9, Quantity = 197, EntryDate = new DateTime(2025, 2, 26, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 154.80m, SupplierName = "Mega Market Dağıtım", Status = true },
            new { ProductEntryId = 10, ProductId = 10, Quantity = 210, EntryDate = new DateTime(2025, 3, 4, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 205.20m, SupplierName = "Anadolu Tedarik A.Ş.", Status = true },
            new { ProductEntryId = 11, ProductId = 11, Quantity = 223, EntryDate = new DateTime(2025, 3, 10, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 64.73m, SupplierName = "Marmara Gross Dağıtım", Status = true },
            new { ProductEntryId = 12, ProductId = 12, Quantity = 236, EntryDate = new DateTime(2025, 3, 16, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 115.13m, SupplierName = "Ege Lojistik Gıda", Status = true },
            new { ProductEntryId = 13, ProductId = 13, Quantity = 249, EntryDate = new DateTime(2025, 3, 22, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 251.93m, SupplierName = "Akdeniz Sarf Deposu", Status = true },
            new { ProductEntryId = 14, ProductId = 14, Quantity = 262, EntryDate = new DateTime(2025, 3, 28, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 93.53m, SupplierName = "Karadeniz Toptan", Status = true },
            new { ProductEntryId = 15, ProductId = 15, Quantity = 275, EntryDate = new DateTime(2025, 4, 3, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 208.73m, SupplierName = "Başkent Kırtasiye", Status = true },
            new { ProductEntryId = 16, ProductId = 16, Quantity = 288, EntryDate = new DateTime(2025, 4, 9, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 39.53m, SupplierName = "Hijyen Plus", Status = true },
            new { ProductEntryId = 17, ProductId = 17, Quantity = 81, EntryDate = new DateTime(2025, 4, 15, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 61.13m, SupplierName = "OfisNet Tedarik", Status = false },
            new { ProductEntryId = 18, ProductId = 18, Quantity = 94, EntryDate = new DateTime(2025, 4, 21, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 71.93m, SupplierName = "Doğa Pet Ürünleri", Status = true },
            new { ProductEntryId = 19, ProductId = 19, Quantity = 107, EntryDate = new DateTime(2025, 4, 27, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 35.93m, SupplierName = "Mega Market Dağıtım", Status = true },
            new { ProductEntryId = 20, ProductId = 20, Quantity = 120, EntryDate = new DateTime(2025, 5, 3, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 122.33m, SupplierName = "Anadolu Tedarik A.Ş.", Status = true },
            new { ProductEntryId = 21, ProductId = 21, Quantity = 133, EntryDate = new DateTime(2025, 5, 9, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 158.33m, SupplierName = "Marmara Gross Dağıtım", Status = true },
            new { ProductEntryId = 22, ProductId = 22, Quantity = 146, EntryDate = new DateTime(2025, 5, 15, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 179.93m, SupplierName = "Ege Lojistik Gıda", Status = true },
            new { ProductEntryId = 23, ProductId = 23, Quantity = 159, EntryDate = new DateTime(2025, 5, 21, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 143.93m, SupplierName = "Akdeniz Sarf Deposu", Status = true },
            new { ProductEntryId = 24, ProductId = 24, Quantity = 172, EntryDate = new DateTime(2025, 5, 27, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 129.53m, SupplierName = "Karadeniz Toptan", Status = true },
            new { ProductEntryId = 25, ProductId = 25, Quantity = 185, EntryDate = new DateTime(2025, 6, 2, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 575.93m, SupplierName = "Başkent Kırtasiye", Status = true },
            new { ProductEntryId = 26, ProductId = 26, Quantity = 198, EntryDate = new DateTime(2025, 6, 8, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 107.93m, SupplierName = "Hijyen Plus", Status = true },
            new { ProductEntryId = 27, ProductId = 27, Quantity = 211, EntryDate = new DateTime(2025, 6, 14, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 136.73m, SupplierName = "OfisNet Tedarik", Status = true },
            new { ProductEntryId = 28, ProductId = 28, Quantity = 224, EntryDate = new DateTime(2025, 6, 20, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 179.93m, SupplierName = "Doğa Pet Ürünleri", Status = true },
            new { ProductEntryId = 29, ProductId = 29, Quantity = 237, EntryDate = new DateTime(2025, 6, 26, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 86.33m, SupplierName = "Mega Market Dağıtım", Status = true },
            new { ProductEntryId = 30, ProductId = 30, Quantity = 250, EntryDate = new DateTime(2025, 7, 2, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 93.53m, SupplierName = "Anadolu Tedarik A.Ş.", Status = true },
            new { ProductEntryId = 31, ProductId = 31, Quantity = 263, EntryDate = new DateTime(2025, 7, 8, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 215.93m, SupplierName = "Marmara Gross Dağıtım", Status = true },
            new { ProductEntryId = 32, ProductId = 32, Quantity = 276, EntryDate = new DateTime(2025, 7, 14, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 323.93m, SupplierName = "Ege Lojistik Gıda", Status = true },
            new { ProductEntryId = 33, ProductId = 33, Quantity = 289, EntryDate = new DateTime(2025, 7, 20, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 115.13m, SupplierName = "Akdeniz Sarf Deposu", Status = true },
            new { ProductEntryId = 34, ProductId = 34, Quantity = 82, EntryDate = new DateTime(2025, 7, 26, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 82.73m, SupplierName = "Karadeniz Toptan", Status = true },
            new { ProductEntryId = 35, ProductId = 35, Quantity = 95, EntryDate = new DateTime(2025, 8, 1, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 53.93m, SupplierName = "Başkent Kırtasiye", Status = true },
            new { ProductEntryId = 36, ProductId = 36, Quantity = 108, EntryDate = new DateTime(2025, 8, 7, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 122.33m, SupplierName = "Hijyen Plus", Status = true },
            new { ProductEntryId = 37, ProductId = 37, Quantity = 121, EntryDate = new DateTime(2025, 8, 13, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 50.33m, SupplierName = "OfisNet Tedarik", Status = true },
            new { ProductEntryId = 38, ProductId = 38, Quantity = 134, EntryDate = new DateTime(2025, 8, 19, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 107.93m, SupplierName = "Doğa Pet Ürünleri", Status = true },
            new { ProductEntryId = 39, ProductId = 39, Quantity = 147, EntryDate = new DateTime(2025, 8, 25, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 28.73m, SupplierName = "Mega Market Dağıtım", Status = false },
            new { ProductEntryId = 40, ProductId = 40, Quantity = 160, EntryDate = new DateTime(2025, 8, 31, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 136.73m, SupplierName = "Anadolu Tedarik A.Ş.", Status = true },
            new { ProductEntryId = 41, ProductId = 41, Quantity = 173, EntryDate = new DateTime(2025, 9, 6, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 208.73m, SupplierName = "Marmara Gross Dağıtım", Status = true },
            new { ProductEntryId = 42, ProductId = 42, Quantity = 186, EntryDate = new DateTime(2025, 9, 12, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 115.13m, SupplierName = "Ege Lojistik Gıda", Status = true },
            new { ProductEntryId = 43, ProductId = 43, Quantity = 199, EntryDate = new DateTime(2025, 9, 18, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 179.93m, SupplierName = "Akdeniz Sarf Deposu", Status = true },
            new { ProductEntryId = 44, ProductId = 44, Quantity = 212, EntryDate = new DateTime(2025, 9, 24, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 172.73m, SupplierName = "Karadeniz Toptan", Status = true },
            new { ProductEntryId = 45, ProductId = 45, Quantity = 225, EntryDate = new DateTime(2025, 9, 30, 11, 0, 0, DateTimeKind.Utc), PurchasePrice = 287.93m, SupplierName = "Başkent Kırtasiye", Status = true },
            new { ProductEntryId = 46, ProductId = 46, Quantity = 238, EntryDate = new DateTime(2025, 10, 6, 12, 0, 0, DateTimeKind.Utc), PurchasePrice = 158.33m, SupplierName = "Hijyen Plus", Status = true },
            new { ProductEntryId = 47, ProductId = 47, Quantity = 251, EntryDate = new DateTime(2025, 10, 12, 13, 0, 0, DateTimeKind.Utc), PurchasePrice = 93.53m, SupplierName = "OfisNet Tedarik", Status = true },
            new { ProductEntryId = 48, ProductId = 48, Quantity = 264, EntryDate = new DateTime(2025, 10, 18, 8, 0, 0, DateTimeKind.Utc), PurchasePrice = 143.93m, SupplierName = "Doğa Pet Ürünleri", Status = true },
            new { ProductEntryId = 49, ProductId = 49, Quantity = 277, EntryDate = new DateTime(2025, 10, 24, 9, 0, 0, DateTimeKind.Utc), PurchasePrice = 64.73m, SupplierName = "Mega Market Dağıtım", Status = true },
            new { ProductEntryId = 50, ProductId = 50, Quantity = 290, EntryDate = new DateTime(2025, 10, 30, 10, 0, 0, DateTimeKind.Utc), PurchasePrice = 50.33m, SupplierName = "Anadolu Tedarik A.Ş.", Status = true }
        );
        }
    }
}
