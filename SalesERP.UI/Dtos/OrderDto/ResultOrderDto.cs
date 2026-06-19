namespace SalesERP.UI.Dtos.OrderDto
{
    public class ResultOrderDto
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public string Description { get; set; }
        public string DeliveryAddress { get; set; }

        // Customer
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        // User
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}
