namespace SalesERP.UI.Dtos.InventoryDto
{
    public class CreateSalesOrderDto
    {
        public int CustomerId { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateSalesOrderItemDto> Items { get; set; } = [];
    }

    public class CreateSalesOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateSalesOrderResultDto
    {
        public int OrderId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
