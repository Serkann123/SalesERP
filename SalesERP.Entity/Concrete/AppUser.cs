using Microsoft.AspNetCore.Identity;

namespace SalesERP.Entity.Concrete
{
    public class AppUser : IdentityUser<int>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? ImageUrl { get; set; }
        public List<Order> Orders { get; set; }
    }
}
