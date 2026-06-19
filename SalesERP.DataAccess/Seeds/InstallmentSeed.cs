using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class InstallmentSeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Installment>().HasData(
         new { InstallmentId = 1, InvoiceId = 1, InstallmentNumber = 1, Amount = 359.60m, DueDate = new DateTime(2025, 2, 14, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 2, InvoiceId = 2, InstallmentNumber = 1, Amount = 1449.50m, DueDate = new DateTime(2025, 2, 24, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 3, InvoiceId = 3, InstallmentNumber = 1, Amount = 1499.40m, DueDate = new DateTime(2025, 3, 6, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 4, InvoiceId = 4, InstallmentNumber = 1, Amount = 959.20m, DueDate = new DateTime(2025, 3, 16, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 5, InvoiceId = 5, InstallmentNumber = 1, Amount = 764.55m, DueDate = new DateTime(2025, 3, 21, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 6, InvoiceId = 5, InstallmentNumber = 2, Amount = 934.45m, DueDate = new DateTime(2025, 4, 20, 14, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 7, InvoiceId = 6, InstallmentNumber = 1, Amount = 2998.80m, DueDate = new DateTime(2025, 3, 31, 15, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 8, InvoiceId = 7, InstallmentNumber = 1, Amount = 1048.50m, DueDate = new DateTime(2025, 4, 10, 9, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 9, InvoiceId = 8, InstallmentNumber = 1, Amount = 389.70m, DueDate = new DateTime(2025, 4, 30, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 10, InvoiceId = 9, InstallmentNumber = 1, Amount = 395.82m, DueDate = new DateTime(2025, 5, 5, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 11, InvoiceId = 9, InstallmentNumber = 2, Amount = 483.78m, DueDate = new DateTime(2025, 6, 4, 12, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 12, InvoiceId = 10, InstallmentNumber = 1, Amount = 1249.50m, DueDate = new DateTime(2025, 5, 15, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 13, InvoiceId = 11, InstallmentNumber = 1, Amount = 449.40m, DueDate = new DateTime(2025, 5, 25, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 14, InvoiceId = 12, InstallmentNumber = 1, Amount = 1279.20m, DueDate = new DateTime(2025, 6, 4, 15, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 15, InvoiceId = 13, InstallmentNumber = 1, Amount = 899.00m, DueDate = new DateTime(2025, 6, 14, 9, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 16, InvoiceId = 14, InstallmentNumber = 1, Amount = 755.46m, DueDate = new DateTime(2025, 6, 19, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 17, InvoiceId = 14, InstallmentNumber = 2, Amount = 923.34m, DueDate = new DateTime(2025, 7, 19, 10, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 18, InvoiceId = 15, InstallmentNumber = 1, Amount = 5248.50m, DueDate = new DateTime(2025, 6, 29, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 19, InvoiceId = 16, InstallmentNumber = 1, Amount = 3398.00m, DueDate = new DateTime(2025, 7, 9, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 20, InvoiceId = 17, InstallmentNumber = 1, Amount = 569.70m, DueDate = new DateTime(2025, 7, 19, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 21, InvoiceId = 18, InstallmentNumber = 1, Amount = 459.60m, DueDate = new DateTime(2025, 7, 29, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 22, InvoiceId = 19, InstallmentNumber = 1, Amount = 652.27m, DueDate = new DateTime(2025, 8, 3, 15, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 23, InvoiceId = 19, InstallmentNumber = 2, Amount = 797.23m, DueDate = new DateTime(2025, 9, 2, 15, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 24, InvoiceId = 20, InstallmentNumber = 1, Amount = 1199.40m, DueDate = new DateTime(2025, 8, 13, 9, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 25, InvoiceId = 21, InstallmentNumber = 1, Amount = 1239.20m, DueDate = new DateTime(2025, 8, 23, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 26, InvoiceId = 22, InstallmentNumber = 1, Amount = 598.80m, DueDate = new DateTime(2025, 9, 12, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 27, InvoiceId = 23, InstallmentNumber = 1, Amount = 1011.83m, DueDate = new DateTime(2025, 9, 17, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 28, InvoiceId = 23, InstallmentNumber = 2, Amount = 1236.67m, DueDate = new DateTime(2025, 10, 17, 13, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 29, InvoiceId = 24, InstallmentNumber = 1, Amount = 3198.00m, DueDate = new DateTime(2025, 9, 27, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 30, InvoiceId = 25, InstallmentNumber = 1, Amount = 569.70m, DueDate = new DateTime(2025, 10, 7, 15, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 31, InvoiceId = 26, InstallmentNumber = 1, Amount = 519.60m, DueDate = new DateTime(2025, 10, 17, 9, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 32, InvoiceId = 27, InstallmentNumber = 1, Amount = 848.75m, DueDate = new DateTime(2025, 10, 27, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 33, InvoiceId = 28, InstallmentNumber = 1, Amount = 242.73m, DueDate = new DateTime(2025, 11, 1, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 34, InvoiceId = 28, InstallmentNumber = 2, Amount = 296.67m, DueDate = new DateTime(2025, 12, 1, 11, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 35, InvoiceId = 29, InstallmentNumber = 1, Amount = 799.20m, DueDate = new DateTime(2025, 11, 11, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 36, InvoiceId = 30, InstallmentNumber = 1, Amount = 7999.00m, DueDate = new DateTime(2025, 11, 21, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 37, InvoiceId = 31, InstallmentNumber = 1, Amount = 5398.80m, DueDate = new DateTime(2025, 12, 1, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 38, InvoiceId = 32, InstallmentNumber = 1, Amount = 598.50m, DueDate = new DateTime(2025, 12, 11, 15, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 39, InvoiceId = 33, InstallmentNumber = 1, Amount = 1979.10m, DueDate = new DateTime(2025, 12, 16, 9, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 40, InvoiceId = 33, InstallmentNumber = 2, Amount = 2418.90m, DueDate = new DateTime(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 41, InvoiceId = 34, InstallmentNumber = 1, Amount = 898.50m, DueDate = new DateTime(2025, 12, 26, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 42, InvoiceId = 35, InstallmentNumber = 1, Amount = 1140.00m, DueDate = new DateTime(2026, 1, 5, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 43, InvoiceId = 36, InstallmentNumber = 1, Amount = 424.50m, DueDate = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 44, InvoiceId = 37, InstallmentNumber = 1, Amount = 1079.40m, DueDate = new DateTime(2026, 1, 25, 13, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 45, InvoiceId = 38, InstallmentNumber = 1, Amount = 1079.64m, DueDate = new DateTime(2026, 1, 30, 14, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 46, InvoiceId = 38, InstallmentNumber = 2, Amount = 1319.56m, DueDate = new DateTime(2026, 3, 1, 14, 0, 0, DateTimeKind.Utc), IsPaid = false, Status = true },
         new { InstallmentId = 47, InvoiceId = 39, InstallmentNumber = 1, Amount = 4798.80m, DueDate = new DateTime(2026, 2, 19, 9, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 48, InvoiceId = 40, InstallmentNumber = 1, Amount = 5248.50m, DueDate = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 49, InvoiceId = 41, InstallmentNumber = 1, Amount = 4300.00m, DueDate = new DateTime(2026, 3, 11, 11, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true },
         new { InstallmentId = 50, InvoiceId = 42, InstallmentNumber = 1, Amount = 74.11m, DueDate = new DateTime(2026, 3, 16, 12, 0, 0, DateTimeKind.Utc), IsPaid = true, Status = true }
     );
        }
    }
}
