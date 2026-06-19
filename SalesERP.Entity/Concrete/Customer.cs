
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Customer : BaseEntity
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public int CustomerType { get; set; }
        public List<Order> Orders { get; set; }
    }
}
