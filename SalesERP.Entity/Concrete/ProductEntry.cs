using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class ProductEntry : BaseEntity
    {
        public int ProductEntryId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string SupplierName { get; set; }

        public Product Product { get; set; }
        public List<StockMovement> StockMovements { get; set; } = [];
    }
}
