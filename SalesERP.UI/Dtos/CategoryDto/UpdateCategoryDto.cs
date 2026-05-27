
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.CategoryDto
{
    public class UpdateCategoryDto
    {
        [FromHashids]
        public int CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
    }
}
