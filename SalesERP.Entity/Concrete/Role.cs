
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Role: IDeletable
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public List<User> Users { get; set; }
    }
}
