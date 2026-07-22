using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Constants;

namespace SalesERP.Api.Tests.PostgreSql;

[Collection(PostgreSqlCollection.Name)]
public sealed class PostgreSqlInventoryWorkflowTests
{
    private readonly PostgreSqlApiFactory _factory;
    public PostgreSqlInventoryWorkflowTests(PostgreSqlApiFactory factory) => _factory = factory;

    [Fact]
    public async Task ReceiveUpdateReverseStock_UpdatesBalanceMovementsAndUsesForUpdate()
    {
        var productId = await CreateProductAsync();
        var received = await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 20, PurchasePrice = 5, EntryDate = DateTime.UtcNow, SupplierName = " PG Tedarikçi " }));
        received.Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(20);

        var updated = await Inventory(i => i.UpdateStockEntryAsync(new UpdateProductEntryDto { ProductEntryId = received.EntityId!.Value, ProductId = productId, Quantity = 27, PurchasePrice = 6, EntryDate = DateTime.UtcNow, SupplierName = "Güncel", Status = true }));
        updated.Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(27);

        var reversed = await Inventory(i => i.ReverseStockEntryAsync(received.EntityId.Value));
        reversed.Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(0);
        var entryActive = await _factory.DbAsync(db => db.ProductEntries.IgnoreQueryFilters().Where(x => x.ProductEntryId == received.EntityId).Select(x => x.Status).SingleAsync());
        entryActive.Should().BeFalse();
    }

    [Fact]
    public async Task ReverseStock_RollsBackWhenCurrentStockIsInsufficient()
    {
        var productId = await CreateProductAsync();
        var entry = await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 10, PurchasePrice = 5, EntryDate = DateTime.UtcNow, SupplierName = "Tedarikçi" }));
        await _factory.DbAsync(db => db.Products.Where(x => x.ProductId == productId).ExecuteUpdateAsync(s => s.SetProperty(x => x.StockQuantity, 2)));
        var result = await Inventory(i => i.ReverseStockEntryAsync(entry.EntityId!.Value));
        result.Succeeded.Should().BeFalse();
        (await ProductStock(productId)).Should().Be(2);
        (await _factory.DbAsync(db => db.ProductEntries.Where(x => x.ProductEntryId == entry.EntityId).AnyAsync())).Should().BeTrue();
    }

    [Fact]
    public async Task PendingConfirmCancel_FollowsStatusAndStockRules()
    {
        var productId = await CreateProductAsync();
        await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 12, PurchasePrice = 5, EntryDate = DateTime.UtcNow, SupplierName = "Tedarikçi" }));
        var (customerId, userId) = await ActiveCustomerAndUser();
        var pending = await Inventory(i => i.CreatePendingOrderAsync(new CreateSalesOrderDto { CustomerId = customerId, DeliveryAddress = "Test adresi", Items = [new CreateSalesOrderItemDto { ProductId = productId, Quantity = 5 }] }, userId));
        pending.Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(12, "pending aşamasında stok düşmemeli");
        (await Inventory(i => i.ConfirmOrderAsync(pending.EntityId!.Value))).Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(7);
        (await Inventory(i => i.ConfirmOrderAsync(pending.EntityId.Value))).Succeeded.Should().BeFalse();
        (await Inventory(i => i.CancelOrderAsync(pending.EntityId.Value))).Succeeded.Should().BeTrue();
        (await ProductStock(productId)).Should().Be(12);
        (await Inventory(i => i.CancelOrderAsync(pending.EntityId.Value))).Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task ShipDeliver_OnlyAllowValidStateTransitions()
    {
        var orderId = await CreateConfirmedOrderAsync();
        (await Inventory(i => i.MarkOrderDeliveredAsync(orderId))).Succeeded.Should().BeFalse();
        (await Inventory(i => i.MarkOrderShippedAsync(orderId))).Succeeded.Should().BeTrue();
        (await Inventory(i => i.CancelOrderAsync(orderId))).Succeeded.Should().BeFalse();
        (await Inventory(i => i.MarkOrderDeliveredAsync(orderId))).Succeeded.Should().BeTrue();
        var status = await _factory.DbAsync(db => db.Orders.Where(x => x.OrderId == orderId).Select(x => x.OrderStatus).SingleAsync());
        status.Should().Be(OrderStatuses.Delivered);
    }

    [Fact]
    public async Task ConcurrentConfirm_OnlyOneSucceedsAndStockNeverBecomesNegative()
    {
        var productId = await CreateProductAsync();
        await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 5, PurchasePrice = 1, EntryDate = DateTime.UtcNow, SupplierName = "T" }));
        var (customerId, userId) = await ActiveCustomerAndUser();
        var order = await Inventory(i => i.CreatePendingOrderAsync(new CreateSalesOrderDto { CustomerId = customerId, DeliveryAddress = "Adres", Items = [new CreateSalesOrderItemDto { ProductId = productId, Quantity = 5 }] }, userId));
        var attempts = await Task.WhenAll(
            Inventory(i => i.ConfirmOrderAsync(order.EntityId!.Value)),
            Inventory(i => i.ConfirmOrderAsync(order.EntityId!.Value)));
        attempts.Count(x => x.Succeeded).Should().Be(1);
        (await ProductStock(productId)).Should().Be(0);
    }

    [Fact]
    public async Task TwoOrdersCompetingForLastStock_OnlyOneCanConsumeIt()
    {
        var productId = await CreateProductAsync();
        await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 4, PurchasePrice = 1, EntryDate = DateTime.UtcNow, SupplierName = "T" }));
        var (customerId, userId) = await ActiveCustomerAndUser();
        async Task<int> Pending() => (await Inventory(i => i.CreatePendingOrderAsync(new CreateSalesOrderDto { CustomerId = customerId, DeliveryAddress = "Adres", Items = [new CreateSalesOrderItemDto { ProductId = productId, Quantity = 4 }] }, userId))).EntityId!.Value;
        var first = await Pending(); var second = await Pending();
        var results = await Task.WhenAll(Inventory(i => i.ConfirmOrderAsync(first)), Inventory(i => i.ConfirmOrderAsync(second)));
        results.Count(x => x.Succeeded).Should().Be(1);
        (await ProductStock(productId)).Should().Be(0);
    }

    [Fact]
    public async Task StockConsistency_UsesRealMovementRows()
    {
        var productId = await CreateProductAsync();
        await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 9, PurchasePrice = 1, EntryDate = DateTime.UtcNow, SupplierName = "T" }));
        var row = (await Inventory(i => i.CheckConsistencyAsync())).Single(x => x.ProductId == productId);
        row.IsConsistent.Should().BeTrue();
        await _factory.DbAsync(db => db.Products.Where(x => x.ProductId == productId).ExecuteUpdateAsync(s => s.SetProperty(x => x.StockQuantity, 8)));
        row = (await Inventory(i => i.CheckConsistencyAsync())).Single(x => x.ProductId == productId);
        row.IsConsistent.Should().BeFalse();
    }

    private Task<T> Inventory<T>(Func<IInventoryService, Task<T>> action) => _factory.ServiceAsync(sp => action(sp.GetRequiredService<IInventoryService>()));
    private Task<int> ProductStock(int id) => _factory.DbAsync(db => db.Products.Where(x => x.ProductId == id).Select(x => x.StockQuantity).SingleAsync());
    private async Task<int> CreateProductAsync() => await _factory.DbAsync(async db =>
    {
        var category = new Category { Name = "PG-INV-" + Guid.NewGuid().ToString("N"), Status = true };
        db.Categories.Add(category); await db.SaveChangesAsync();
        var product = new Product { Name = "PG-Product-" + Guid.NewGuid().ToString("N"), CategoryId = category.CategoryId, Price = 10, Status = true };
        db.Products.Add(product); await db.SaveChangesAsync(); return product.ProductId;
    });
    private Task<(int CustomerId, int UserId)> ActiveCustomerAndUser() => _factory.DbAsync(async db =>
    {
        var customerId = await db.Customers.Where(x => x.Status).Select(x => x.CustomerId).FirstAsync();
        var userId = await db.Users.Where(x => x.Status).Select(x => x.Id).FirstAsync();
        return (customerId, userId);
    });
    private async Task<int> CreateConfirmedOrderAsync()
    {
        var productId = await CreateProductAsync();
        await Inventory(i => i.ReceiveStockAsync(new CreateProductEntryDto { ProductId = productId, Quantity = 5, PurchasePrice = 1, EntryDate = DateTime.UtcNow, SupplierName = "T" }));
        var (customerId, userId) = await ActiveCustomerAndUser();
        var pending = await Inventory(i => i.CreatePendingOrderAsync(new CreateSalesOrderDto { CustomerId = customerId, DeliveryAddress = "Adres", Items = [new CreateSalesOrderItemDto { ProductId = productId, Quantity = 1 }] }, userId));
        (await Inventory(i => i.ConfirmOrderAsync(pending.EntityId!.Value))).Succeeded.Should().BeTrue();
        return pending.EntityId.Value;
    }
}
