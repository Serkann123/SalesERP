namespace SalesERP.DTO.ProductEntryDto
{
    public class UpdateProductEntryDto : BaseUpdateDto
    {
        public int ProductEntryId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string SupplierName { get; set; }
    }
}
