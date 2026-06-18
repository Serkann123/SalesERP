using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.StockMovementDto
{
    public class UpdateStockMovementDto
    {
        [FromHashids]
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}
