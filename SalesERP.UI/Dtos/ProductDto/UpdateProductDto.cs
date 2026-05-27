using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.ProductDto
{
    public class UpdateProductDto
    {
        [FromHashids]
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
        public int? CategoryId { get; set; }
        public int? StockQuantity { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
    }
}
