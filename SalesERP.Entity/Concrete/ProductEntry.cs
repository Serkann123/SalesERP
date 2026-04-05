using SalesERP.Entity.Abstract;
using System.ComponentModel.DataAnnotations;

namespace SalesERP.Entity.Concrete
{
    public class ProductEntry : IDeletable
    {
        public int ProductEntryId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string SupplierName { get; set; }
        public bool Status { get; set; }

        public Product Product { get; set; }
    }
}
