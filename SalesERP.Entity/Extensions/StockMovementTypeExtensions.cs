using SalesERP.Entity.Enum;

namespace SalesERP.Entity.Extensions
{
    public static class StockMovementTypeExtensions
    {
        public static bool IncreasesStock(this StockMovementType type) => type is
            StockMovementType.OpeningBalance or
            StockMovementType.StockEntry or
            StockMovementType.StockEntryCorrectionIncrease or
            StockMovementType.SaleCancellation;

        public static int ToSignedQuantity(this StockMovementType type, int quantity) =>
            type.IncreasesStock() ? quantity : -quantity;
    }
}
