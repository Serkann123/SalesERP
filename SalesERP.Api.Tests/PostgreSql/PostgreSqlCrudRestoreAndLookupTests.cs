using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SalesERP.DTO.InstallmentDto;
using SalesERP.DTO.InvoiceDto;
using SalesERP.DTO.PaymentDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlCrudRestoreAndLookupTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlCrudRestoreAndLookupTests(PostgreSqlApiFactory factory) => _factory = factory;

    [Fact]
    public async Task InvoicePaymentInstallment_FullCrudAndSoftDelete_WorkOnPostgreSql()
    {
        using var client = await _factory.CreateAdminClientAsync();
        var orderId = await _factory.DbAsync(db => db.Orders.Where(x => x.Status).Select(x => x.OrderId).FirstAsync());
        var number = "PG-INV-" + Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("/api/Invoice", new CreateInvoiceDto { OrderId = orderId, InvoiceNumber = number, Date = DateTime.UtcNow, TotalAmount = 118, TaxAmount = 18, NetAmount = 100, InvoiceStatus = "Open" })).StatusCode.Should().Be(HttpStatusCode.OK);
        var invoiceId = await _factory.DbAsync(db => db.Invoices.Where(x => x.InvoiceNumber == number).Select(x => x.InvoiceId).SingleAsync());

        var paymentMarker = "PG-PAY-" + Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("/api/Payment", new CreatePaymentDto { InvoiceId = invoiceId, PaymentDate = DateTime.UtcNow, Amount = 50.25m, PaymentType = "Kart", Description = paymentMarker })).StatusCode.Should().Be(HttpStatusCode.OK);
        var paymentId = await _factory.DbAsync(db => db.Payments.Where(x => x.Description == paymentMarker).Select(x => x.PaymentId).SingleAsync());

        var due = DateTime.UtcNow.Date.AddDays(40);
        var installmentNo = Random.Shared.Next(10, 110);
        (await client.PostAsJsonAsync("/api/Installment", new CreateInstallmentDto { InvoiceId = invoiceId, InstallmentNumber = installmentNo, Amount = 50.25m, DueDate = due, IsPaid = false })).StatusCode.Should().Be(HttpStatusCode.OK);
        var installmentId = await _factory.DbAsync(db => db.Installments.Where(x => x.InvoiceId == invoiceId && x.InstallmentNumber == installmentNo).Select(x => x.InstallmentId).SingleAsync());

        (await client.PutAsJsonAsync("/api/Payment", new UpdatePaymentDto { PaymentId = paymentId, InvoiceId = invoiceId, PaymentDate = DateTime.UtcNow, Amount = 60.50m, PaymentType = "Nakit", Description = paymentMarker, Status = true })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.PutAsJsonAsync("/api/Installment", new UpdateInstallmentDto { InstallmentId = installmentId, InvoiceId = invoiceId, InstallmentNumber = installmentNo, Amount = 60.50m, DueDate = due, IsPaid = true, Status = true })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.DeleteAsync($"/api/Payment/{paymentId}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.DeleteAsync($"/api/Installment/{installmentId}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.DeleteAsync($"/api/Invoice/{invoiceId}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.DbAsync(db => db.Invoices.IgnoreQueryFilters().SingleAsync(x => x.InvoiceId == invoiceId))).Status.Should().BeFalse();
    }

    [Fact]
    public async Task Restore_ListsAndReactivatesInactiveCategory()
    {
        var category = await _factory.DbAsync(async db =>
        {
            var value = new Category { Name = "PG-RESTORE-" + Guid.NewGuid().ToString("N"), Status = false };
            db.Categories.Add(value); await db.SaveChangesAsync(); return value;
        });
        using var client = await _factory.CreateAdminClientAsync();
        var list = await client.GetStringAsync("/api/Restore");
        list.Should().Contain(category.Name);
        (await client.PostAsync($"/api/Restore/category/{category.CategoryId}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.DbAsync(db => db.Categories.SingleAsync(x => x.CategoryId == category.CategoryId))).Status.Should().BeTrue();
    }

    [Fact]
    public async Task Restore_CategoryNameConflict_Returns409AndLeavesInactive()
    {
        var ids = await _factory.DbAsync(async db =>
        {
            var name = "PG-CONFLICT-" + Guid.NewGuid().ToString("N");
            var active = new Category { Name = name, Status = true };
            var passive = new Category { Name = name.ToUpperInvariant(), Status = false };
            db.Categories.AddRange(active, passive); await db.SaveChangesAsync(); return (active.CategoryId, passive.CategoryId);
        });
        using var client = await _factory.CreateAdminClientAsync();
        (await client.PostAsync($"/api/Restore/category/{ids.Item2}", null)).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await _factory.DbAsync(db => db.Categories.IgnoreQueryFilters().SingleAsync(x => x.CategoryId == ids.Item2))).Status.Should().BeFalse();
    }

    [Fact]
    public async Task Restore_ProductRequiresActiveParentCategory()
    {
        var productId = await _factory.DbAsync(async db =>
        {
            var category = new Category { Name = "PG-PARENT-" + Guid.NewGuid().ToString("N"), Status = false };
            db.Categories.Add(category); await db.SaveChangesAsync();
            var product = new Product { Name = "PG-CHILD-" + Guid.NewGuid().ToString("N"), CategoryId = category.CategoryId, Price = 1, Status = false };
            db.Products.Add(product); await db.SaveChangesAsync(); return product.ProductId;
        });
        using var client = await _factory.CreateAdminClientAsync();
        (await client.PostAsync($"/api/Restore/product/{productId}", null)).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("product/categories")]
    [InlineData("order/customers")]
    [InlineData("order/users")]
    [InlineData("installment/invoices")]
    [InlineData("payment/invoices")]
    [InlineData("invoice/orders")]
    [InlineData("order-detail/orders")]
    [InlineData("order-detail/products")]
    [InlineData("product-entry/products")]
    [InlineData("stock-movement/products")]
    [InlineData("users/roles")]
    public async Task EveryLookup_ExecutesAgainstPostgreSql(string endpoint)
    {
        using var client = await _factory.CreateAdminClientAsync();
        var response = await client.GetAsync("/api/Lookup/" + endpoint);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
    }

    [Theory]
    [InlineData("Category")]
    [InlineData("Customer")]
    [InlineData("Product")]
    [InlineData("Order")]
    [InlineData("ProductEntry")]
    [InlineData("StockMovement")]
    [InlineData("Invoice")]
    [InlineData("Payment")]
    [InlineData("Installment")]
    [InlineData("Users")]
    [InlineData("Roles")]
    [InlineData("RolePermission")]
    [InlineData("Restore")]
    public async Task ProtectedReadEndpoints_WithNoJwt_Return401(string endpoint)
    {
        var response = await _factory.CreateClient().GetAsync("/api/" + endpoint);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
