namespace SalesERP.UI.Dtos.StockMovementDto
{
    public class ResultStockMovementDto
    {
        public int StockMovementId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        // Product
        public string ProductName { get; set; }
    }
}
