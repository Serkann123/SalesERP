namespace SalesERP.DTO.StockMovementDto
{
    public class UpdateStockMovementDto : BaseUpdateDto
    {
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
