using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.UI.E2ETests.Infrastructure;

/// <summary>
/// Yalnızca Testcontainers tarafından oluşturulan geçici E2E veritabanını hazırlar.
/// Canlı/geliştirme veritabanlarında kullanılmaz; test container'ı kapanınca veriler de silinir.
/// </summary>
internal static class UiE2ETestDataSeeder
{
    public static async Task SeedAsync(SalesERPContext db)
    {
        if (await db.Customers.AnyAsync())
            return;

        var testRole = new AppRole
        {
            Name = "E2E Test Rolü",
            NormalizedName = "E2E TEST ROLÜ",
            Description = "Rol-yetki E2E ekran testi için geçici rol.",
            Status = true
        };

        var category = new Category
        {
            Name = "E2E Test Kategorisi",
            Description = "Yalnızca geçici E2E veritabanında kullanılır.",
            Status = true
        };

        var customer = new Customer
        {
            Name = "E2E Market",
            Phone = "05550000000",
            Address = "E2E Test Adresi No:1",
            City = "İstanbul",
            District = "Kadıköy",
            CustomerType = CustomerTypeEnum.Grocery,
            Status = true
        };

        db.Roles.Add(testRole);
        db.Categories.Add(category);
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        var product = new Product
        {
            Name = "E2E Test Ürünü",
            Description = "Geçici ürün kaydı",
            Price = 25.50m,
            CategoryId = category.CategoryId,
            Status = true
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        var entry = new ProductEntry
        {
            ProductId = product.ProductId,
            Quantity = 20,
            EntryDate = DateTime.UtcNow.AddDays(-1),
            PurchasePrice = 15m,
            SupplierName = "E2E Test Tedarikçisi",
            Status = true
        };

        var order = new Order
        {
            CustomerId = customer.CustomerId,
            UserId = 1,
            OrderDate = DateTime.UtcNow.AddDays(-1),
            TotalAmount = 25.50m,
            OrderStatus = "Pending",
            Description = "E2E test siparişi",
            DeliveryAddress = customer.Address,
            Status = true
        };

        db.ProductEntries.Add(entry);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var invoice = new Invoice
        {
            OrderId = order.OrderId,
            InvoiceNumber = $"E2E-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Date = DateTime.UtcNow,
            TotalAmount = 25.50m,
            TaxAmount = 4.25m,
            NetAmount = 21.25m,
            InvoiceStatus = "Pending",
            Status = true
        };

        db.Invoices.Add(invoice);
        await db.SaveChangesAsync();

        db.Payments.Add(new Payment
        {
            InvoiceId = invoice.InvoiceId,
            PaymentDate = DateTime.UtcNow,
            Amount = 10m,
            PaymentType = "Cash",
            Description = "E2E test ödemesi",
            Status = true
        });

        db.Installments.Add(new Installment
        {
            InvoiceId = invoice.InvoiceId,
            InstallmentNumber = 1,
            Amount = 15.50m,
            DueDate = DateTime.UtcNow.AddDays(30),
            IsPaid = false,
            Status = true
        });

        await db.SaveChangesAsync();

        // StockQuantity private setter olduğu için test stoğunu veritabanında güvenli biçimde hazırla.
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE products SET stock_quantity = 20 WHERE product_id = {product.ProductId}");
    }
}
