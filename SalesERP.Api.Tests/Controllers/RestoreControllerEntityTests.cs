using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Controllers;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Controllers;

public sealed class RestoreControllerEntityTests
{
    [Theory]
    [InlineData("category")]
    [InlineData("product")]
    [InlineData("customer")]
    [InlineData("user")]
    [InlineData("role")]
    [InlineData("installment")]
    [InlineData("payment")]
    [InlineData("invoice")]
    public async Task MissingInactiveEntity_Returns404(string entity)
    {
        await using var db = Context();
        Status(await new RestoreController(db).Restore(entity, 999999, default)).Should().Be(404);
    }

    [Fact]
    public async Task CategoryRestore_SuccessSetsStatusTrue()
    {
        await using var db = Context();
        var item = new Category { CategoryId = 8001, Name = "Pasif", Status = false };
        db.Categories.Add(item); await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("category", 8001, default)).Should().Be(200);
        item.Status.Should().BeTrue();
    }

    [Fact]
    public async Task CategoryRestore_DuplicateActiveName_Returns409()
    {
        await using var db = Context();
        db.Categories.AddRange(
            new Category
            {
                CategoryId = 8011,
                Name = "Test Kategori",
                Status = false
            },
            new Category
            {
                CategoryId = 8012,
                Name = "TEST KATEGORÝ",
                Status = true
            });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("category", 8011, default)).Should().Be(409);
    }

    [Fact]
    public async Task CustomerRestore_DuplicatePhoneReturns409_OtherwiseSucceeds()
    {
        await using var db = Context();
        db.Customers.AddRange(Customer(8021, false, "05320000001"), Customer(8022, true, "05320000001"), Customer(8023, false, "05320000002"));
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("customer", 8021, default)).Should().Be(409);
        Status(await new RestoreController(db).Restore("customer", 8023, default)).Should().Be(200);
    }

    [Fact]
    public async Task ProductRestore_RequiresActiveCategory()
    {
        await using var db = Context();
        db.Categories.AddRange(
            new Category { CategoryId = 8031, Name = "Pasif", Status = false },
            new Category { CategoryId = 8032, Name = "Aktif", Status = true });
        db.Products.AddRange(
            new Product { ProductId = 8033, Name = "U1", Price = 1, CategoryId = 8031, Status = false },
            new Product { ProductId = 8034, Name = "U2", Price = 1, CategoryId = 8032, Status = false });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("product", 8033, default)).Should().Be(409);
        Status(await new RestoreController(db).Restore("product", 8034, default)).Should().Be(200);
    }

    [Fact]
    public async Task RoleRestore_DuplicateNormalizedNameReturns409_OtherwiseSucceeds()
    {
        await using var db = Context();
        db.Roles.AddRange(
            new AppRole { Id = 8041, Name = "Test", NormalizedName = "TEST", Status = false },
            new AppRole { Id = 8042, Name = "Test2", NormalizedName = "TEST", Status = true },
            new AppRole { Id = 8043, Name = "Diger", NormalizedName = "DIGER", Status = false });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("role", 8041, default)).Should().Be(409);
        Status(await new RestoreController(db).Restore("role", 8043, default)).Should().Be(200);
    }

    [Fact]
    public async Task UserRestore_RequiresActiveRole()
    {
        await using var db = Context();
        var role = new AppRole { Id = 8051, Name = "Aktif", NormalizedName = "AKTIF", Status = true };
        db.Roles.Add(role);
        db.Users.AddRange(
     new AppUser
     {
         Id = 8052,
         Name = "Test",
         Surname = "Kullanýcý",
         UserName = "norole",
         NormalizedUserName = "NOROLE",
         Email = "n@x.com",
         NormalizedEmail = "N@X.COM",
         Status = false
     },
     new AppUser
     {
         Id = 8053,
         Name = "Test",
         Surname = "Yetkili",
         UserName = "roleuser",
         NormalizedUserName = "ROLEUSER",
         Email = "r@x.com",
         NormalizedEmail = "R@X.COM",
         Status = false
     });
        db.UserRoles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int> { UserId = 8053, RoleId = 8051 });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("user", 8052, default)).Should().Be(409);
        Status(await new RestoreController(db).Restore("user", 8053, default)).Should().Be(200);
    }

    [Theory]
    [InlineData("installment")]
    [InlineData("payment")]
    public async Task InvoiceChildren_RequireActiveInvoice(string type)
    {
        await using var db = Context();
        var order = new Order { OrderId = 8061, CustomerId = 1, UserId = 1, Description = "D", DeliveryAddress = "A", Status = true };
        var invoice = new Invoice { InvoiceId = 8062, OrderId = 8061, InvoiceNumber = "I", InvoiceStatus = "Open", Status = false };
        db.Orders.Add(order); db.Invoices.Add(invoice);
        db.Installments.Add(new Installment { InstallmentId = 8063, InvoiceId = 8062, Status = false });
        db.Payments.Add(new Payment { PaymentId = 8064, InvoiceId = 8062, PaymentType = "N", Description = "D", Status = false });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore(type, type == "installment" ? 8063 : 8064, default)).Should().Be(409);
    }

    [Fact]
    public async Task InvoiceRestore_RequiresActiveOrder()
    {
        await using var db = Context();
        db.Orders.Add(new Order { OrderId = 8071, CustomerId = 1, UserId = 1, Description = "D", DeliveryAddress = "A", Status = false });
        db.Invoices.Add(new Invoice { InvoiceId = 8072, OrderId = 8071, InvoiceNumber = "I", InvoiceStatus = "Open", Status = false });
        await db.SaveChangesAsync();
        Status(await new RestoreController(db).Restore("invoice", 8072, default)).Should().Be(409);
    }

    private static SalesERPContext Context() => new(new DbContextOptionsBuilder<SalesERPContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static Customer Customer(int id, bool status, string phone) => new() { CustomerId = id, Name = "M", Phone = phone, Address = "A", City = "C", District = "D", Status = status };
    private static int Status(IActionResult result) => result is ObjectResult o ? o.StatusCode ?? 200 : result is StatusCodeResult s ? s.StatusCode : 200;
}
