
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class StockMovement:IDeletable
    {
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public Product Product { get; set; }
    }
}
