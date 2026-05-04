namespace SalesERP.UI.Dtos.ProductDto
{
    public class ResultProductsWithCategory
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public bool Status { get; set; }
    }
}
