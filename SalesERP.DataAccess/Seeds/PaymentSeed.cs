using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public static class PaymentSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>().HasData(
            new { PaymentId = 1, InvoiceId = 1, PaymentDate = new DateTime(2025, 1, 17, 10, 0, 0, DateTimeKind.Utc), Amount = 359.60m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 2, InvoiceId = 2, PaymentDate = new DateTime(2025, 1, 27, 11, 0, 0, DateTimeKind.Utc), Amount = 1449.50m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 3, InvoiceId = 3, PaymentDate = new DateTime(2025, 2, 6, 12, 0, 0, DateTimeKind.Utc), Amount = 1499.40m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 4, InvoiceId = 4, PaymentDate = new DateTime(2025, 2, 16, 13, 0, 0, DateTimeKind.Utc), Amount = 959.20m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 5, InvoiceId = 5, PaymentDate = new DateTime(2025, 2, 23, 14, 0, 0, DateTimeKind.Utc), Amount = 764.55m, PaymentType = "BankTransfer", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 6, InvoiceId = 7, PaymentDate = new DateTime(2025, 3, 13, 9, 0, 0, DateTimeKind.Utc), Amount = 1048.50m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 7, InvoiceId = 8, PaymentDate = new DateTime(2025, 4, 2, 11, 0, 0, DateTimeKind.Utc), Amount = 389.70m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 8, InvoiceId = 9, PaymentDate = new DateTime(2025, 4, 9, 12, 0, 0, DateTimeKind.Utc), Amount = 395.82m, PaymentType = "CreditCard", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 9, InvoiceId = 10, PaymentDate = new DateTime(2025, 4, 17, 13, 0, 0, DateTimeKind.Utc), Amount = 1249.50m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 10, InvoiceId = 11, PaymentDate = new DateTime(2025, 4, 27, 14, 0, 0, DateTimeKind.Utc), Amount = 449.40m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 11, InvoiceId = 12, PaymentDate = new DateTime(2025, 5, 7, 15, 0, 0, DateTimeKind.Utc), Amount = 1279.20m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 12, InvoiceId = 14, PaymentDate = new DateTime(2025, 5, 24, 10, 0, 0, DateTimeKind.Utc), Amount = 755.46m, PaymentType = "Cash", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 13, InvoiceId = 15, PaymentDate = new DateTime(2025, 6, 1, 11, 0, 0, DateTimeKind.Utc), Amount = 5248.50m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 14, InvoiceId = 16, PaymentDate = new DateTime(2025, 6, 11, 12, 0, 0, DateTimeKind.Utc), Amount = 3398.00m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 15, InvoiceId = 17, PaymentDate = new DateTime(2025, 6, 21, 13, 0, 0, DateTimeKind.Utc), Amount = 569.70m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 16, InvoiceId = 18, PaymentDate = new DateTime(2025, 7, 1, 14, 0, 0, DateTimeKind.Utc), Amount = 459.60m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 17, InvoiceId = 19, PaymentDate = new DateTime(2025, 7, 8, 15, 0, 0, DateTimeKind.Utc), Amount = 652.27m, PaymentType = "BankTransfer", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 18, InvoiceId = 20, PaymentDate = new DateTime(2025, 7, 16, 9, 0, 0, DateTimeKind.Utc), Amount = 1199.40m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 19, InvoiceId = 21, PaymentDate = new DateTime(2025, 7, 26, 10, 0, 0, DateTimeKind.Utc), Amount = 1239.20m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 20, InvoiceId = 22, PaymentDate = new DateTime(2025, 8, 15, 12, 0, 0, DateTimeKind.Utc), Amount = 598.80m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 21, InvoiceId = 23, PaymentDate = new DateTime(2025, 8, 22, 13, 0, 0, DateTimeKind.Utc), Amount = 1011.83m, PaymentType = "CreditCard", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 22, InvoiceId = 24, PaymentDate = new DateTime(2025, 8, 30, 14, 0, 0, DateTimeKind.Utc), Amount = 3198.00m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 23, InvoiceId = 25, PaymentDate = new DateTime(2025, 9, 9, 15, 0, 0, DateTimeKind.Utc), Amount = 569.70m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 24, InvoiceId = 26, PaymentDate = new DateTime(2025, 9, 19, 9, 0, 0, DateTimeKind.Utc), Amount = 519.60m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 25, InvoiceId = 27, PaymentDate = new DateTime(2025, 9, 29, 10, 0, 0, DateTimeKind.Utc), Amount = 848.75m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 26, InvoiceId = 28, PaymentDate = new DateTime(2025, 10, 6, 11, 0, 0, DateTimeKind.Utc), Amount = 242.73m, PaymentType = "Cash", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 27, InvoiceId = 29, PaymentDate = new DateTime(2025, 10, 14, 12, 0, 0, DateTimeKind.Utc), Amount = 799.20m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 28, InvoiceId = 30, PaymentDate = new DateTime(2025, 10, 24, 13, 0, 0, DateTimeKind.Utc), Amount = 7999.00m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 29, InvoiceId = 31, PaymentDate = new DateTime(2025, 11, 3, 14, 0, 0, DateTimeKind.Utc), Amount = 5398.80m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 30, InvoiceId = 32, PaymentDate = new DateTime(2025, 11, 13, 15, 0, 0, DateTimeKind.Utc), Amount = 598.50m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 31, InvoiceId = 33, PaymentDate = new DateTime(2025, 11, 20, 9, 0, 0, DateTimeKind.Utc), Amount = 1979.10m, PaymentType = "BankTransfer", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 32, InvoiceId = 34, PaymentDate = new DateTime(2025, 11, 28, 10, 0, 0, DateTimeKind.Utc), Amount = 898.50m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 33, InvoiceId = 35, PaymentDate = new DateTime(2025, 12, 8, 11, 0, 0, DateTimeKind.Utc), Amount = 1140.00m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 34, InvoiceId = 36, PaymentDate = new DateTime(2025, 12, 18, 12, 0, 0, DateTimeKind.Utc), Amount = 424.50m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 35, InvoiceId = 37, PaymentDate = new DateTime(2025, 12, 28, 13, 0, 0, DateTimeKind.Utc), Amount = 1079.40m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 36, InvoiceId = 38, PaymentDate = new DateTime(2026, 1, 4, 14, 0, 0, DateTimeKind.Utc), Amount = 1079.64m, PaymentType = "CreditCard", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 37, InvoiceId = 39, PaymentDate = new DateTime(2026, 1, 22, 9, 0, 0, DateTimeKind.Utc), Amount = 4798.80m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 38, InvoiceId = 40, PaymentDate = new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc), Amount = 5248.50m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 39, InvoiceId = 41, PaymentDate = new DateTime(2026, 2, 11, 11, 0, 0, DateTimeKind.Utc), Amount = 4300.00m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 40, InvoiceId = 42, PaymentDate = new DateTime(2026, 2, 18, 12, 0, 0, DateTimeKind.Utc), Amount = 74.11m, PaymentType = "Cash", Description = "Kýsmi tahsilat alýndý", Status = true },
            new { PaymentId = 41, InvoiceId = 43, PaymentDate = new DateTime(2026, 2, 26, 13, 0, 0, DateTimeKind.Utc), Amount = 799.60m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 42, InvoiceId = 44, PaymentDate = new DateTime(2026, 3, 8, 14, 0, 0, DateTimeKind.Utc), Amount = 649.50m, PaymentType = "BankTransfer", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 43, InvoiceId = 45, PaymentDate = new DateTime(2026, 3, 18, 15, 0, 0, DateTimeKind.Utc), Amount = 419.40m, PaymentType = "Cash", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 44, InvoiceId = 46, PaymentDate = new DateTime(2026, 3, 28, 9, 0, 0, DateTimeKind.Utc), Amount = 1919.20m, PaymentType = "CreditCard", Description = "Fatura tutarýnýn tamamý tahsil edildi", Status = true },
            new { PaymentId = 45, InvoiceId = 47, PaymentDate = new DateTime(2026, 4, 4, 10, 0, 0, DateTimeKind.Utc), Amount = 854.55m, PaymentType = "BankTransfer", Description = "Kýsmi tahsilat alýndý", Status = true }
             );
        }
    }
}
