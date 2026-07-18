using Microsoft.AspNetCore.Identity;
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class AppUser : IdentityUser<int>, IDeletable
    {
        public string Name { get; set; }

        public string Surname { get; set; }

        public string? ImageUrl { get; set; }
        public bool Status { get; set; } = true;

        public List<Order> Orders { get; set; }
        public List<RefreshToken> RefreshTokens { get; set; }
    }
}
