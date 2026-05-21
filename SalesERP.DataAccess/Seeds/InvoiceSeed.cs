using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public static class InvoiceSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>().HasData(
            new { InvoiceId = 1, OrderId = 1, InvoiceNumber = "ERP-2025-00001", Date = new DateTime(2025, 1, 16, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 359.60m, TaxAmount = 59.93m, NetAmount = 299.67m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 2, OrderId = 2, InvoiceNumber = "ERP-2025-00002", Date = new DateTime(2025, 1, 26, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 1449.50m, TaxAmount = 241.58m, NetAmount = 1207.92m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 3, OrderId = 3, InvoiceNumber = "ERP-2025-00003", Date = new DateTime(2025, 2, 5, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 1499.40m, TaxAmount = 249.90m, NetAmount = 1249.50m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 4, OrderId = 4, InvoiceNumber = "ERP-2025-00004", Date = new DateTime(2025, 2, 15, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 959.20m, TaxAmount = 159.87m, NetAmount = 799.33m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 5, OrderId = 5, InvoiceNumber = "ERP-2025-00005", Date = new DateTime(2025, 2, 20, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 1699.00m, TaxAmount = 283.17m, NetAmount = 1415.83m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 6, OrderId = 6, InvoiceNumber = "ERP-2025-00006", Date = new DateTime(2025, 3, 2, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 2998.80m, TaxAmount = 499.80m, NetAmount = 2499.00m, InvoiceStatus = "Unpaid", Status = true },
            new { InvoiceId = 7, OrderId = 7, InvoiceNumber = "ERP-2025-00007", Date = new DateTime(2025, 3, 12, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 1048.50m, TaxAmount = 174.75m, NetAmount = 873.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 8, OrderId = 9, InvoiceNumber = "ERP-2025-00008", Date = new DateTime(2025, 4, 1, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 389.70m, TaxAmount = 64.95m, NetAmount = 324.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 9, OrderId = 10, InvoiceNumber = "ERP-2025-00009", Date = new DateTime(2025, 4, 6, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 879.60m, TaxAmount = 146.60m, NetAmount = 733.00m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 10, OrderId = 11, InvoiceNumber = "ERP-2025-00010", Date = new DateTime(2025, 4, 16, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 1249.50m, TaxAmount = 208.25m, NetAmount = 1041.25m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 11, OrderId = 12, InvoiceNumber = "ERP-2025-00011", Date = new DateTime(2025, 4, 26, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 449.40m, TaxAmount = 74.90m, NetAmount = 374.50m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 12, OrderId = 13, InvoiceNumber = "ERP-2025-00012", Date = new DateTime(2025, 5, 6, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 1279.20m, TaxAmount = 213.20m, NetAmount = 1066.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 13, OrderId = 14, InvoiceNumber = "ERP-2025-00013", Date = new DateTime(2025, 5, 16, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 899.00m, TaxAmount = 149.83m, NetAmount = 749.17m, InvoiceStatus = "Unpaid", Status = true },
            new { InvoiceId = 14, OrderId = 15, InvoiceNumber = "ERP-2025-00014", Date = new DateTime(2025, 5, 21, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 1678.80m, TaxAmount = 279.80m, NetAmount = 1399.00m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 15, OrderId = 16, InvoiceNumber = "ERP-2025-00015", Date = new DateTime(2025, 5, 31, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 5248.50m, TaxAmount = 874.75m, NetAmount = 4373.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 16, OrderId = 17, InvoiceNumber = "ERP-2025-00016", Date = new DateTime(2025, 6, 10, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 3398.00m, TaxAmount = 566.33m, NetAmount = 2831.67m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 17, OrderId = 18, InvoiceNumber = "ERP-2025-00017", Date = new DateTime(2025, 6, 20, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 569.70m, TaxAmount = 94.95m, NetAmount = 474.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 18, OrderId = 19, InvoiceNumber = "ERP-2025-00018", Date = new DateTime(2025, 6, 30, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 459.60m, TaxAmount = 76.60m, NetAmount = 383.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 19, OrderId = 20, InvoiceNumber = "ERP-2025-00019", Date = new DateTime(2025, 7, 5, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 1449.50m, TaxAmount = 241.58m, NetAmount = 1207.92m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 20, OrderId = 21, InvoiceNumber = "ERP-2025-00020", Date = new DateTime(2025, 7, 15, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 1199.40m, TaxAmount = 199.90m, NetAmount = 999.50m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 21, OrderId = 22, InvoiceNumber = "ERP-2025-00021", Date = new DateTime(2025, 7, 25, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 1239.20m, TaxAmount = 206.53m, NetAmount = 1032.67m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 22, OrderId = 24, InvoiceNumber = "ERP-2025-00022", Date = new DateTime(2025, 8, 14, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 598.80m, TaxAmount = 99.80m, NetAmount = 499.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 23, OrderId = 25, InvoiceNumber = "ERP-2025-00023", Date = new DateTime(2025, 8, 19, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 2248.50m, TaxAmount = 374.75m, NetAmount = 1873.75m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 24, OrderId = 26, InvoiceNumber = "ERP-2025-00024", Date = new DateTime(2025, 8, 29, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 3198.00m, TaxAmount = 533.00m, NetAmount = 2665.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 25, OrderId = 27, InvoiceNumber = "ERP-2025-00025", Date = new DateTime(2025, 9, 8, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 569.70m, TaxAmount = 94.95m, NetAmount = 474.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 26, OrderId = 28, InvoiceNumber = "ERP-2025-00026", Date = new DateTime(2025, 9, 18, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 519.60m, TaxAmount = 86.60m, NetAmount = 433.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 27, OrderId = 29, InvoiceNumber = "ERP-2025-00027", Date = new DateTime(2025, 9, 28, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 848.75m, TaxAmount = 141.46m, NetAmount = 707.29m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 28, OrderId = 30, InvoiceNumber = "ERP-2025-00028", Date = new DateTime(2025, 10, 3, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 539.40m, TaxAmount = 89.90m, NetAmount = 449.50m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 29, OrderId = 31, InvoiceNumber = "ERP-2025-00029", Date = new DateTime(2025, 10, 13, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 799.20m, TaxAmount = 133.20m, NetAmount = 666.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 30, OrderId = 32, InvoiceNumber = "ERP-2025-00030", Date = new DateTime(2025, 10, 23, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 7999.00m, TaxAmount = 1333.17m, NetAmount = 6665.83m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 31, OrderId = 33, InvoiceNumber = "ERP-2025-00031", Date = new DateTime(2025, 11, 2, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 5398.80m, TaxAmount = 899.80m, NetAmount = 4499.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 32, OrderId = 34, InvoiceNumber = "ERP-2025-00032", Date = new DateTime(2025, 11, 12, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 598.50m, TaxAmount = 99.75m, NetAmount = 498.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 33, OrderId = 35, InvoiceNumber = "ERP-2025-00033", Date = new DateTime(2025, 11, 17, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 4398.00m, TaxAmount = 733.00m, NetAmount = 3665.00m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 34, OrderId = 36, InvoiceNumber = "ERP-2025-00034", Date = new DateTime(2025, 11, 27, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 898.50m, TaxAmount = 149.75m, NetAmount = 748.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 35, OrderId = 37, InvoiceNumber = "ERP-2025-00035", Date = new DateTime(2025, 12, 7, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 1140.00m, TaxAmount = 190.00m, NetAmount = 950.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 36, OrderId = 38, InvoiceNumber = "ERP-2025-00036", Date = new DateTime(2025, 12, 17, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 424.50m, TaxAmount = 70.75m, NetAmount = 353.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 37, OrderId = 39, InvoiceNumber = "ERP-2025-00037", Date = new DateTime(2025, 12, 27, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 1079.40m, TaxAmount = 179.90m, NetAmount = 899.50m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 38, OrderId = 40, InvoiceNumber = "ERP-2025-00038", Date = new DateTime(2026, 1, 1, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 2399.20m, TaxAmount = 399.87m, NetAmount = 1999.33m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 39, OrderId = 42, InvoiceNumber = "ERP-2025-00039", Date = new DateTime(2026, 1, 21, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 4798.80m, TaxAmount = 799.80m, NetAmount = 3999.00m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 40, OrderId = 43, InvoiceNumber = "ERP-2025-00040", Date = new DateTime(2026, 1, 31, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 5248.50m, TaxAmount = 874.75m, NetAmount = 4373.75m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 41, OrderId = 44, InvoiceNumber = "ERP-2025-00041", Date = new DateTime(2026, 2, 10, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 4300.00m, TaxAmount = 716.67m, NetAmount = 3583.33m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 42, OrderId = 45, InvoiceNumber = "ERP-2025-00042", Date = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 164.70m, TaxAmount = 27.45m, NetAmount = 137.25m, InvoiceStatus = "PartiallyPaid", Status = true },
            new { InvoiceId = 43, OrderId = 46, InvoiceNumber = "ERP-2025-00043", Date = new DateTime(2026, 2, 25, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 799.60m, TaxAmount = 133.27m, NetAmount = 666.33m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 44, OrderId = 47, InvoiceNumber = "ERP-2025-00044", Date = new DateTime(2026, 3, 7, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 649.50m, TaxAmount = 108.25m, NetAmount = 541.25m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 45, OrderId = 48, InvoiceNumber = "ERP-2025-00045", Date = new DateTime(2026, 3, 17, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 419.40m, TaxAmount = 69.90m, NetAmount = 349.50m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 46, OrderId = 49, InvoiceNumber = "ERP-2025-00046", Date = new DateTime(2026, 3, 27, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 1919.20m, TaxAmount = 319.87m, NetAmount = 1599.33m, InvoiceStatus = "Paid", Status = true },
            new { InvoiceId = 47, OrderId = 50, InvoiceNumber = "ERP-2025-00047", Date = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 1899.00m, TaxAmount = 316.50m, NetAmount = 1582.50m, InvoiceStatus = "PartiallyPaid", Status = true }
        );

        }
    }
}
