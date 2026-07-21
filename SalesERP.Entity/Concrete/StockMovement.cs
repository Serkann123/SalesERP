
using SalesERP.Entity.Abstract;
using SalesERP.Entity.Enum;

namespace SalesERP.Entity.Concrete
{
    public class StockMovement : BaseEntity
    {
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public StockMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public int? ProductEntryId { get; set; }
        public int? OrderId { get; set; }

        public Product Product { get; set; }
        public ProductEntry? ProductEntry { get; set; }
        public Order? Order { get; set; }
    }
}
