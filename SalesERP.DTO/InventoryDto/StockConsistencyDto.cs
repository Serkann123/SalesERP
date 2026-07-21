namespace SalesERP.DTO.InventoryDto
{
    public class StockConsistencyDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int CalculatedStock { get; set; }
        public int Difference => CurrentStock - CalculatedStock;
        public bool IsConsistent => Difference == 0;
    }
}
