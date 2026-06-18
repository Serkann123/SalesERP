using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.ProductEntryDto
{
    public class UpdateProductEntryDto
    {
        [FromHashids]
        public int ProductEntryId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string SupplierName { get; set; }
        public bool Status { get; set; }
    }
}
