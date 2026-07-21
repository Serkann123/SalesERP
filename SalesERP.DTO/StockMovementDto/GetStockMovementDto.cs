using SalesERP.Entity.Enum;

namespace SalesERP.DTO.StockMovementDto
{
    public class GetStockMovementDto
    {
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public StockMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public int? ProductEntryId { get; set; }
        public int? OrderId { get; set; }
    }
}
