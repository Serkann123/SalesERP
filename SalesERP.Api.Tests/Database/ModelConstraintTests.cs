using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Database;

public sealed class ModelConstraintTests
{
    private static SalesERPContext Context() => new(
        new DbContextOptionsBuilder<SalesERPContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Theory]
    [InlineData(typeof(Category), nameof(Category.CategoryId))]
    [InlineData(typeof(Customer), nameof(Customer.CustomerId))]
    [InlineData(typeof(Product), nameof(Product.ProductId))]
    [InlineData(typeof(Order), nameof(Order.OrderId))]
    [InlineData(typeof(Invoice), nameof(Invoice.InvoiceId))]
    [InlineData(typeof(Payment), nameof(Payment.PaymentId))]
    [InlineData(typeof(Installment), nameof(Installment.InstallmentId))]
    [InlineData(typeof(ProductEntry), nameof(ProductEntry.ProductEntryId))]
    [InlineData(typeof(StockMovement), nameof(StockMovement.StockMovementId))]
    public void EveryBusinessEntity_HasExpectedPrimaryKey(Type entityType, string key)
    {
        using var db = Context();
        db.Model.FindEntityType(entityType)!.FindPrimaryKey()!.Properties.Select(x => x.Name).Should().ContainSingle(key);
    }

    [Fact]
    public void RolePermission_HasCompositeKey()
    {
        using var db = Context();
        db.Model.FindEntityType(typeof(RolePermission))!.FindPrimaryKey()!.Properties.Select(x => x.Name)
            .Should().BeEquivalentTo(nameof(RolePermission.RoleId), nameof(RolePermission.PermissionId));
    }
}
