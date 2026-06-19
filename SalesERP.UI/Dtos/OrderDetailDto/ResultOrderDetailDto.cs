namespace SalesERP.UI.Dtos.OrderDetailDto
{
    public class ResultOrderDetailDto
    {
        public int OrderDetailId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        // Product
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
        public int ProductStockQuantity { get; set; }
        public string ProductDescription { get; set; }

        // Order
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
