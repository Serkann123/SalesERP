using SalesERP.Business.Inventory;
using SalesERP.Entity.Enum;

namespace SalesERP.Api.Tests.Unit;

public sealed class StockConsistencyCalculatorTests
{
    [Fact]
    public void Calculate_SumsAllMovementTypes_AndFlagsMismatch()
    {
        var products = new[] { new ProductStockSnapshot(1, "Kalem", 7) };
        var movements = new[]
        {
            new StockMovementSnapshot(1, StockMovementType.StockEntry, 10),
            new StockMovementSnapshot(1, StockMovementType.Sale, 4),
            new StockMovementSnapshot(1, StockMovementType.SaleCancellation, 1)
        };

        var result = StockConsistencyCalculator.Calculate(products, movements).Single();

        result.CurrentStock.Should().Be(7);
        result.CalculatedStock.Should().Be(7);
        result.IsConsistent.Should().BeTrue();
    }

    [Fact]
    public void Calculate_ProductWithoutMovement_HasCalculatedZero()
    {
        var result = StockConsistencyCalculator.Calculate(
            new[] { new ProductStockSnapshot(4, "Bos", 3) },
            Array.Empty<StockMovementSnapshot>()).Single();

        result.CalculatedStock.Should().Be(0);
        result.IsConsistent.Should().BeFalse();
    }

    [Fact]
    public void Calculate_ReturnsProductsOrderedById()
    {
        var result = StockConsistencyCalculator.Calculate(
            new[] { new ProductStockSnapshot(9, "B", 0), new ProductStockSnapshot(2, "A", 0) },
            Array.Empty<StockMovementSnapshot>());

        result.Select(x => x.ProductId).Should().Equal(2, 9);
    }
}
