using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesERP.Business.Abstract;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlEveryReadFilterAndRestoreTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlEveryReadFilterAndRestoreTests(PostgreSqlApiFactory factory) => _factory = factory;

    public static IEnumerable<object[]> ListFilters()
    {
        yield return ["Category", "Name=*a"];
        yield return ["Customer", "Name=*a"];
        yield return ["Product", "Name=*a"];
        yield return ["ProductEntry", "SupplierName=*a"];
        yield return ["Invoice", "InvoiceNumber=*INV"];
        yield return ["Payment", "PaymentType=*a"];
        yield return ["Installment", "InstallmentNumber>0"];
        yield return ["Users", "UserName=*a"];
        yield return ["Roles", "Name=*a"];
        yield return ["Order", "OrderStatus=*e"];
        yield return ["OrderDetail", "OrderId>0"];
        yield return ["StockMovement", "ProductId>0"];
    }

    [Theory]
    [MemberData(nameof(ListFilters))]
    public async Task EveryListEndpoint_FilterOrderPaging_ExecutesOnPostgreSql(string endpoint, string filter)
    {
        using var client = await _factory.CreateAdminClientAsync();
        var response = await client.GetAsync($"/api/{endpoint}?filter={Uri.EscapeDataString(filter)}&page=1&pageSize=5");
        response.StatusCode.Should().Be(HttpStatusCode.OK, $"{endpoint} filtresi gerçek PostgreSQL üzerinde çalışmalıdır");
        var json = await response.Content.ReadAsStringAsync();
        json.Should().Contain("totalCount").And.Contain("data");
    }

    public static IEnumerable<object[]> DetailEndpoints()
    {
        yield return ["Category", "Categories", "CategoryId"];
        yield return ["Customer", "Customers", "CustomerId"];
        yield return ["Product", "Products", "ProductId"];
        yield return ["ProductEntry", "ProductEntries", "ProductEntryId"];
        yield return ["Invoice", "Invoices", "InvoiceId"];
        yield return ["Payment", "Payments", "PaymentId"];
        yield return ["Installment", "Installments", "InstallmentId"];
        yield return ["Users", "Users", "Id"];
        yield return ["Roles", "Roles", "Id"];
        yield return ["Order", "Orders", "OrderId"];
        yield return ["OrderDetail", "OrderDetails", "OrderDetailId"];
        yield return ["StockMovement", "StockMovements", "StockMovementId"];
    }

    [Theory]
    [MemberData(nameof(DetailEndpoints))]
    public async Task EveryDetailEndpoint_ReturnsExistingAndRejectsMissing(string endpoint, string table, string key)
    {
        var id = await FirstActiveId(table, key);
        using var client = await _factory.CreateAdminClientAsync();
        (await client.GetAsync($"/api/{endpoint}/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/{endpoint}/2147483647")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Restore_AllNineSupportedEntityTypes_SucceedWithValidParents()
    {
        var ids = await SeedInactiveRestoreGraph();
        using var client = await _factory.CreateAdminClientAsync();
        foreach (var item in ids)
        {
            var response = await client.PostAsync($"/api/Restore/{item.Type}/{item.Id}", null);
            response.StatusCode.Should().Be(HttpStatusCode.OK, $"{item.Type} geçerli ilişkilerle restore edilebilmelidir");
        }
    }

    [Fact]
    public async Task Restore_UnknownTypeBadIdAndMissingRecord_ReturnControlled4xx()
    {
        using var client = await _factory.CreateAdminClientAsync();
        (await client.PostAsync("/api/Restore/unknown/1", null)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PostAsync("/api/Restore/category/0", null)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PostAsync("/api/Restore/category/2147483647", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private Task<int> FirstActiveId(string table, string key) => _factory.DbAsync(async db => table switch
    {
        "Categories" => await db.Categories.Where(x => x.Status).OrderBy(x => x.CategoryId).Select(x => x.CategoryId).FirstAsync(),
        "Customers" => await db.Customers.Where(x => x.Status).OrderBy(x => x.CustomerId).Select(x => x.CustomerId).FirstAsync(),
        "Products" => await db.Products.Where(x => x.Status).OrderBy(x => x.ProductId).Select(x => x.ProductId).FirstAsync(),
        "ProductEntries" => await db.ProductEntries.Where(x => x.Status).OrderBy(x => x.ProductEntryId).Select(x => x.ProductEntryId).FirstAsync(),
        "Invoices" => await db.Invoices.Where(x => x.Status).OrderBy(x => x.InvoiceId).Select(x => x.InvoiceId).FirstAsync(),
        "Payments" => await db.Payments.Where(x => x.Status).OrderBy(x => x.PaymentId).Select(x => x.PaymentId).FirstAsync(),
        "Installments" => await db.Installments.Where(x => x.Status).OrderBy(x => x.InstallmentId).Select(x => x.InstallmentId).FirstAsync(),
        "Users" => await db.Users.Where(x => x.Status).OrderBy(x => x.Id).Select(x => x.Id).FirstAsync(),
        "Roles" => await db.Roles.Where(x => x.Status).OrderBy(x => x.Id).Select(x => x.Id).FirstAsync(),
        "Orders" => await db.Orders.Where(x => x.Status).OrderBy(x => x.OrderId).Select(x => x.OrderId).FirstAsync(),
        "OrderDetails" => await db.OrderDetails.Where(x => x.Status).OrderBy(x => x.OrderDetailId).Select(x => x.OrderDetailId).FirstAsync(),
        "StockMovements" => await db.StockMovements.Where(x => x.Status).OrderBy(x => x.StockMovementId).Select(x => x.StockMovementId).FirstAsync(),
        _ => throw new ArgumentOutOfRangeException(nameof(table), $"Denetlenmeyen tablo: {table} ({key})")
    });

    private async Task<List<(string Type, int Id)>> SeedInactiveRestoreGraph()
    {
        var baseIds = await _factory.DbAsync(async db =>
        {
            var category = new Category { Name = "REST-CAT-" + Guid.NewGuid().ToString("N"), Status = true };
            var customer = new Customer { Name = "REST-CUS", Phone = "05" + Random.Shared.NextInt64(100000000, 999999999), Address = "A", City = "C", District = "D", Status = true };
            db.AddRange(category, customer); await db.SaveChangesAsync();
            var product = new Product { Name = "REST-PROD-" + Guid.NewGuid().ToString("N"), Price = 10, CategoryId = category.CategoryId, Status = true };
            db.Products.Add(product); await db.SaveChangesAsync();
            var userId = await db.Users.Where(x => x.Status).Select(x => x.Id).FirstAsync();
            var order = new Order { CustomerId = customer.CustomerId, UserId = userId, OrderDate = DateTime.UtcNow, TotalAmount = 10, OrderStatus = "Pending", Description = "R", DeliveryAddress = "A", Status = true };
            db.Orders.Add(order); await db.SaveChangesAsync();
            return (category.CategoryId, customer.CustomerId, product.ProductId, order.OrderId);
        });

        var entryId = await _factory.ServiceAsync(async sp =>
        {
            var inventory = sp.GetRequiredService<IInventoryService>();
            var made = await inventory.ReceiveStockAsync(new CreateProductEntryDto { ProductId = baseIds.ProductId, Quantity = 2, PurchasePrice = 1, EntryDate = DateTime.UtcNow, SupplierName = "Restore" });
            (await inventory.ReverseStockEntryAsync(made.EntityId!.Value)).Succeeded.Should().BeTrue();
            return made.EntityId.Value;
        });

        var childIds = await _factory.DbAsync(async db =>
        {
            var invoice = new Invoice { OrderId = baseIds.OrderId, InvoiceNumber = "REST-INV-" + Guid.NewGuid().ToString("N"), Date = DateTime.UtcNow, TotalAmount = 10, TaxAmount = 1, NetAmount = 9, InvoiceStatus = "Open", Status = false };
            db.Invoices.Add(invoice); await db.SaveChangesAsync();
            invoice.Status = true; await db.SaveChangesAsync();
            var payment = new Payment { InvoiceId = invoice.InvoiceId, PaymentDate = DateTime.UtcNow, Amount = 1, PaymentType = "Nakit", Description = "R", Status = false };
            var installment = new Installment { InvoiceId = invoice.InvoiceId, InstallmentNumber = 99, Amount = 1, DueDate = DateTime.UtcNow.AddDays(1), Status = false };
            db.AddRange(payment, installment); await db.SaveChangesAsync();
            invoice.Status = false; await db.SaveChangesAsync();
            return (invoice.InvoiceId, payment.PaymentId, installment.InstallmentId);
        });

        var identityIds = await _factory.ServiceAsync(async sp =>
        {
            var roles = sp.GetRequiredService<RoleManager<AppRole>>();
            var users = sp.GetRequiredService<UserManager<AppUser>>();
            var role = new AppRole { Name = "REST-ROLE-" + Guid.NewGuid().ToString("N"), Status = true };
            (await roles.CreateAsync(role)).Succeeded.Should().BeTrue();
            var user = new AppUser { UserName = "rest" + Guid.NewGuid().ToString("N"), Email = Guid.NewGuid().ToString("N") + "@rest.local", Name = "R", Surname = "U", Status = true };
            (await users.CreateAsync(user, "Restore!12345")).Succeeded.Should().BeTrue();
            (await users.AddToRoleAsync(user, role.Name!)).Succeeded.Should().BeTrue();
            user.Status = false; (await users.UpdateAsync(user)).Succeeded.Should().BeTrue();
            role.Status = false; (await roles.UpdateAsync(role)).Succeeded.Should().BeTrue();
            return (RoleId: role.Id, UserId: user.Id);
        });

        await _factory.DbAsync(async db =>
        {
            await db.Categories.Where(x => x.CategoryId == baseIds.CategoryId).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, false));
            await db.Customers.Where(x => x.CustomerId == baseIds.CustomerId).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, false));
            await db.Products.Where(x => x.ProductId == baseIds.ProductId).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, false));
        });

        // Parent bağımlılıkları nedeniyle doğru sırada restore edilir.
        return
        [
            ("category", baseIds.CategoryId), ("product", baseIds.ProductId), ("customer", baseIds.CustomerId),
            ("role", identityIds.RoleId), ("user", identityIds.UserId), ("invoice", childIds.InvoiceId),
            ("payment", childIds.PaymentId), ("installment", childIds.InstallmentId), ("productentry", entryId)
        ];
    }
}
