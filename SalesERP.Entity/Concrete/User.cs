
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class User:IDeletable
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedDate { get; set; }
        public int RoleId { get; set; }
        public bool Status { get; set; }

        public Role Role { get; set; }
        public List<Order> Orders { get; set; }
    }
}
