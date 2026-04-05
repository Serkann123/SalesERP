
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Product : IDeletable
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public Category Category { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public List<StockMovement> StockMovements { get; set; }
        public List<ProductEntry> ProductEntries { get; set; }
    }
}
