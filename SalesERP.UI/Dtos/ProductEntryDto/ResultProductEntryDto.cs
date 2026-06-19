namespace SalesERP.UI.Dtos.ProductEntryDto
{
    public class ResultProductEntryDto
    {
        public int ProductEntryId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string SupplierName { get; set; }

        // Product
        public string ProductName { get; set; }
        public int ProductStockQuantity { get; set; }
        public string ProductImageUrl { get; set; }

        // Category
        public string CategoryName { get; set; }
    }
}
