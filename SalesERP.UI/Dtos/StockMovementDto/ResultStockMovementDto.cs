using SalesERP.Entity.Enum;

namespace SalesERP.UI.Dtos.StockMovementDto
{
    public class ResultStockMovementDto
    {
        public int StockMovementId { get; set; }
        public StockMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public int? ProductEntryId { get; set; }
        public int? OrderId { get; set; }

        // Product
        public string ProductName { get; set; }
    }
}
