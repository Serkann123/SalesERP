
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class OrderDetail : IDeletable
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Status { get; set; }

        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
