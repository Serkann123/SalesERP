namespace SalesERP.DTO.StockMovementDto
{
    public class CreateStockMovementDto : BaseCreateDto
    {
        public int ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
