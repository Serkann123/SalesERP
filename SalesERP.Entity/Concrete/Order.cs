namespace SalesERP.Entity.Concrete
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        public string Description { get; set; }
        public string DeliveryAddress { get; set; }

        public Customer Customer { get; set; }
        public User User { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public List<Invoice> Invoices { get; set; }
    }
}
