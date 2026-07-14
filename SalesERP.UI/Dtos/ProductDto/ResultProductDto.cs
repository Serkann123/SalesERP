namespace SalesERP.UI.Dtos.ProductDto
{
    public class ResultProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public string? Description { get; set; }

        // Category
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
