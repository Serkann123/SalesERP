
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Category : BaseEntity
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Product> Products { get; set; }
    }
}
