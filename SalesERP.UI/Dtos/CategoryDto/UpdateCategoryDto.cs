
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.CategoryDto
{
    public class UpdateCategoryDto : BaseUpdateDto
    {
        [FromHashids]
        public int CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
