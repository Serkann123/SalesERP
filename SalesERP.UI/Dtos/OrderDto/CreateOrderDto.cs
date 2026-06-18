namespace SalesERP.UI.Dtos.OrderDto
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public bool Status { get; set; }
        public string Description { get; set; }
        public string DeliveryAddress { get; set; }
    }
}
