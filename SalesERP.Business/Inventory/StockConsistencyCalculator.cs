using SalesERP.DTO.InventoryDto;
using SalesERP.Entity.Enum;
using SalesERP.Entity.Extensions;

namespace SalesERP.Business.Inventory
{
    public sealed record ProductStockSnapshot(
        int ProductId,
        string ProductName,
        int StockQuantity);

    public sealed record StockMovementSnapshot(
        int ProductId,
        StockMovementType MovementType,
        int Quantity);

    public static class StockConsistencyCalculator
    {
        public static IReadOnlyList<StockConsistencyDto> Calculate(
            IEnumerable<ProductStockSnapshot> products,
            IEnumerable<StockMovementSnapshot> movements)
        {
            var calculatedStocks = movements
                .GroupBy(x => x.ProductId)
                .ToDictionary(
                    x => x.Key,
                    x => x.Sum(y => y.MovementType.ToSignedQuantity(y.Quantity)));

            return products
                .Select(x => new StockConsistencyDto
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    CurrentStock = x.StockQuantity,
                    CalculatedStock = calculatedStocks.GetValueOrDefault(x.ProductId)
                })
                .OrderBy(x => x.ProductId)
                .ToList();
        }
    }
}
