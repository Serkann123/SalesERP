using SalesERP.Business.Inventory;
using SalesERP.Entity.Enum;
using Xunit;

namespace SalesERP.InventoryTests
{
    public class StockConsistencyCalculatorTests
    {
        [Fact]
        public void Calculate_WhenMovementTotalMatchesProductStock_ReturnsConsistent()
        {
            var products = new[]
            {
                new ProductStockSnapshot(1, "Test Ürünü", 85)
            };

            var movements = new[]
            {
                new StockMovementSnapshot(1, StockMovementType.OpeningBalance, 100),
                new StockMovementSnapshot(1, StockMovementType.Sale, 20),
                new StockMovementSnapshot(1, StockMovementType.SaleCancellation, 5)
            };

            var result = StockConsistencyCalculator.Calculate(products, movements);

            Assert.Single(result);
            Assert.True(result[0].IsConsistent);
            Assert.Equal(85, result[0].CalculatedStock);
            Assert.Equal(0, result[0].Difference);
        }

        [Fact]
        public void Calculate_WhenMovementTotalDoesNotMatchProductStock_ReturnsDifference()
        {
            var products = new[]
            {
                new ProductStockSnapshot(1, "Test Ürünü", 80)
            };

            var movements = new[]
            {
                new StockMovementSnapshot(1, StockMovementType.OpeningBalance, 100),
                new StockMovementSnapshot(1, StockMovementType.Sale, 15)
            };

            var result = StockConsistencyCalculator.Calculate(products, movements);

            Assert.False(result[0].IsConsistent);
            Assert.Equal(85, result[0].CalculatedStock);
            Assert.Equal(-5, result[0].Difference);
        }
    }
}
